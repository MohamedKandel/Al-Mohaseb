using System;

namespace Al_Mohaseb_API.Models.DTO;

public class RegisterRequest
{
    public string Fullname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string WAPhone { get; set; } = string.Empty;
    public int Country { get; set; }
    public int City { get; set; }
    public string Password { get; set; } = string.Empty;
    public string PasswordConfirmation { get; set; } = string.Empty;
}