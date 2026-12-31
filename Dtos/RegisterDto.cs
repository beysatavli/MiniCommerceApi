using System.ComponentModel.DataAnnotations;

namespace MiniCommerce.Api.Dtos;

public class RegisterDto
{
    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [MinLength(3)]
    public string FullName { get; set; }

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [MinLength(4)]
    public string Password { get; set; }

    // "Admin" veya "Customer" (Varsayılan: Customer)
    public string Role { get; set; } = "Customer";
}