using System.ComponentModel.DataAnnotations;
namespace CalendarManager.DTOs;
public class LoginDto
{
    [Required(ErrorMessage = "Введите email.")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Введите пароль.")]
    public string Password { get; set; } = string.Empty;
}
