using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniCommerce.Api.Dtos;
using MiniCommerce.Api.Services;

namespace MiniCommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderDto dto)
    {
        var result = await _orderService.CreateOrderAsync(GetUserId(), dto);
        return result.Success ? Ok(new { result.Message, result.Data }) : BadRequest(result.Message);
    }

    [HttpGet("my-orders")]
    public async Task<IActionResult> GetMyOrders() => Ok(await _orderService.GetMyOrdersAsync(GetUserId()));

    // Yalnızca Admin tüm müşterilerin siparişlerini görebilir
    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders() => Ok(await _orderService.GetAllOrdersForAdminAsync());

    // Yalnızca Admin sipariş durumunu (Shipped, Delivered, Cancelled) güncelleyebilir
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string status)
    {
        var result = await _orderService.UpdateOrderStatusAsync(id, status);
        return result.Success ? Ok(result.Message) : NotFound(result.Message);
    }
}