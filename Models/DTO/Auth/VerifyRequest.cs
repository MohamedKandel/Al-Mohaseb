using System;

namespace Al_Mohaseb_API.Models.DTO;

public class VerifyRequest
{
    public string Email { get; set; } = string.Empty;
    public string Otp { get; set; }  = string.Empty;
}