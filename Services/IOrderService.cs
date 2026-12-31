using MiniCommerce.Api.Dtos;

namespace MiniCommerce.Api.Services;

public interface IOrderService
{
    Task<(bool Success, string Message, object? Data)> CreateOrderAsync(int userId, CreateOrderDto dto);
    Task<object> GetMyOrdersAsync(int userId);
    Task<object> GetAllOrdersForAdminAsync();
    Task<(bool Success, string Message)> UpdateOrderStatusAsync(int orderId, string newStatus);
}