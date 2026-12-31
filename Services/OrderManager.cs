using Microsoft.EntityFrameworkCore;
using MiniCommerce.Api.Context;
using MiniCommerce.Api.Dtos;
using MiniCommerce.Api.Entities;

namespace MiniCommerce.Api.Services;

public class OrderManager : IOrderService
{
    private readonly AppDbContext _context;

    public OrderManager(AppDbContext context)
    {
        _context = context;
    }

        public async Task<(bool Success, string Message, object? Data)> CreateOrderAsync(int userId, CreateOrderDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = "Approved",
                TotalAmount = 0
            };

            foreach (var item in dto.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null)
                {
                    await transaction.RollbackAsync();
                    return (false, $"ID'si {item.ProductId} olan ürün bulunamadı.", null);
                }

                if (product.Stock < item.Quantity)
                {
                    await transaction.RollbackAsync();
                    return (false, $"'{product.Name}' ürünü için yeterli stok yok. Mevcut stok: {product.Stock}", null);
                }

                product.Stock -= item.Quantity;

                order.TotalAmount += product.Price * item.Quantity;
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });
            }

            // Kupon Kodu Kontrolü ve İndirim Uygulama
            if (!string.IsNullOrWhiteSpace(dto.CouponCode))
            {
                var normalizedCode = dto.CouponCode.Trim().ToUpper();
                var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Code == normalizedCode && c.IsActive);

                if (coupon == null || coupon.ExpirationDate < DateTime.UtcNow)
                {
                    await transaction.RollbackAsync();
                    return (false, "Girilen indirim kuponu geçersiz veya süresi dolmuş.", null);
                }

                var discount = Math.Round(order.TotalAmount * coupon.DiscountPercentage / 100m, 2);
                order.DiscountAmount = discount;
                order.TotalAmount -= discount;
                order.AppliedCouponCode = coupon.Code;
            }

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, "Sipariş başarıyla oluşturuldu!", new
            {
                order.Id,
                SubTotal = order.TotalAmount + order.DiscountAmount,
                order.DiscountAmount,
                FinalTotalAmount = order.TotalAmount,
                order.AppliedCouponCode,
                order.Status
            });
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


    public async Task<object> GetMyOrdersAsync(int userId)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new
            {
                o.Id,
                o.OrderDate,
                o.TotalAmount,
                o.Status,
                Items = o.OrderItems.Select(oi => new
                {
                    ProductName = oi.Product.Name,
                    oi.Quantity,
                    oi.UnitPrice,
                    SubTotal = oi.Quantity * oi.UnitPrice
                })
            })
            .ToListAsync();
    }

    public async Task<object> GetAllOrdersForAdminAsync()
    {
        return await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .OrderByDescending(o => o.OrderDate)
            .Select(o => new
            {
                o.Id,
                CustomerName = o.User.FullName,
                CustomerEmail = o.User.Email,
                o.OrderDate,
                o.TotalAmount,
                o.Status,
                Items = o.OrderItems.Select(oi => new
                {
                    ProductName = oi.Product.Name,
                    oi.Quantity,
                    oi.UnitPrice
                })
            })
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> UpdateOrderStatusAsync(int orderId, string newStatus)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null) return (false, "Sipariş bulunamadı.");

        order.Status = newStatus;
        await _context.SaveChangesAsync();
        return (true, $"Sipariş durumu '{newStatus}' olarak güncellendi.");
    }
}
