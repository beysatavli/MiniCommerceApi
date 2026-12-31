// Admin kupon üretir, müşteriler kupon kodunun geçerli olup olmadığını kontrol edebilir
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCommerce.Api.Context;
using MiniCommerce.Api.Dtos;
using MiniCommerce.Api.Entities;

namespace MiniCommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CouponsController : ControllerBase
{
    private readonly AppDbContext _context;

    public CouponsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateCouponDto dto)
    {
        var normalizedCode = dto.Code.Trim().ToUpper();
        if (await _context.Coupons.AnyAsync(c => c.Code == normalizedCode))
            return BadRequest("Bu kupon kodu zaten mevcut.");

        var coupon = new Coupon
        {
            Code = normalizedCode,
            DiscountPercentage = dto.DiscountPercentage,
            ExpirationDate = dto.ExpirationDate.ToUniversalTime(),
            IsActive = true
        };

        await _context.Coupons.AddAsync(coupon);
        await _context.SaveChangesAsync();
        return Ok(coupon);
    }

    [HttpGet("validate/{code}")]
    [Authorize]
    public async Task<IActionResult> Validate(string code)
    {
        var normalizedCode = code.Trim().ToUpper();
        var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Code == normalizedCode && c.IsActive);

        if (coupon == null) return NotFound("Geçersiz kupon kodu.");
        if (coupon.ExpirationDate < DateTime.UtcNow) return BadRequest("Bu kuponun süresi dolmuş.");

        return Ok(new { coupon.Code, coupon.DiscountPercentage, coupon.ExpirationDate });
    }
}
