namespace MiniCommerce.Api.Entities;

public class Coupon
{
    public int Id { get; set; }
    public string Code { get; set; } // Örn: "YILBASI20"
    public int DiscountPercentage { get; set; } // Örn: 20 (%20 indirim)
    public DateTime ExpirationDate { get; set; }
    public bool IsActive { get; set; } = true;
}