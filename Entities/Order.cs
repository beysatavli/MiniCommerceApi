namespace MiniCommerce.Api.Entities;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    
    public decimal DiscountAmount { get; set; } = 0;
    
    public string? AppliedCouponCode { get; set; }    
    public string Status { get; set; } = "Pending"; // Pending, Approved, Shipped, Cancelled

    public int UserId { get; set; }
    public User User { get; set; }

    public List<OrderItem> OrderItems { get; set; } = new();
}