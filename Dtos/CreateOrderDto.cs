using System.ComponentModel.DataAnnotations;

namespace MiniCommerce.Api.Dtos;

public class OrderItemRequestDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 1000, ErrorMessage = "Adet en az 1 olmalıdır.")]
    public int Quantity { get; set; }
}

public class CreateOrderDto
{
    [Required]
    [MinLength(1, ErrorMessage = "Sipariş en az 1 ürün içermelidir.")]
    public List<OrderItemRequestDto> Items { get; set; }

    public string? CouponCode { get; set; } //İsteğe bağlı kupon kodu
}