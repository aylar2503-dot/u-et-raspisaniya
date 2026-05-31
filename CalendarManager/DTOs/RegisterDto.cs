using System.ComponentModel.DataAnnotations;
namespace CalendarManager.DTOs;
public class RegisterDto
{
    [Required(ErrorMessage = "Введите имя пользователя.")]
    public string Username { get; set; } = string.Empty;
    [Required(ErrorMessage = "Введите email.")]
    [EmailAddress(ErrorMessage = "Некорректный формат email.")]
    public string Email { get; set; } = string.Empty;
    [Required(ErrorMessage = "Введите пароль.")]
    [MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов.")]
    public string Password { get; set; } = string.Empty;
}
