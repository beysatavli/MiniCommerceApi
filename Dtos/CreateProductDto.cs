using System.ComponentModel.DataAnnotations;

namespace MiniCommerce.Api.Dtos;

public class CreateProductDto
{
    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [MinLength(2)]
    public string Name { get; set; }

    public string Description { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Stok negatif olamaz.")]
    public int Stock { get; set; }
}