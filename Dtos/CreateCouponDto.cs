using System.ComponentModel.DataAnnotations;

namespace MiniCommerce.Api.Dtos;

public class CreateCouponDto
{
    [Required(ErrorMessage = "Kupon kodu zorunludur.")]
    [MinLength(3)]
    public string Code { get; set; }

    [Range(1, 90, ErrorMessage = "İndirim oranı %1 ile %90 arasında olmalıdır.")]
    public int DiscountPercentage { get; set; }

    [Required]
    public DateTime ExpirationDate { get; set; }
}