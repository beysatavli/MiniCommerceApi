using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniCommerce.Api.Context;
using MiniCommerce.Api.Dtos;
using MiniCommerce.Api.Entities;

namespace MiniCommerce.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // Herkes ürünleri listeleyebilir
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _context.Products.OrderBy(x => x.Id).ToListAsync();
        return Ok(products);
    }

    // Yalnızca Admin rolüne sahip kullanıcılar ürün ekleyebilir
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock
        };

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
        return Ok(product);
    }

    // Yalnızca Admin stok güncelleyebilir
    [HttpPatch("{id}/stock")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStock(int id, [FromQuery] int newStock)
    {
        if (newStock < 0) return BadRequest("Stok negatif olamaz.");
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound("Ürün bulunamadı.");

        product.Stock = newStock;
        await _context.SaveChangesAsync();
        return Ok(new { Message = "Stok güncellendi.", product.Name, product.Stock });
    }
    
    // kelime, minimum fiyat, maksimum fiyat ve stokta olma durumuna göre dinamik filtreleme
    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? keyword,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] bool? inStockOnly)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(p => p.Name.ToLower().Contains(keyword.ToLower()) ||
                                     (p.Description != null && p.Description.ToLower().Contains(keyword.ToLower())));

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        if (inStockOnly == true)
            query = query.Where(p => p.Stock > 0);

        return Ok(await query.OrderBy(p => p.Price).ToListAsync());
    }

}