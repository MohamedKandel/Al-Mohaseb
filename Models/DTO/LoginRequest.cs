using System;

namespace Al_Mohaseb_API.Models.DTO;

public class LoginRequest
{
    public string email { get; set; } = string.Empty;
    public string password { get; set; } = string.Empty;
}
