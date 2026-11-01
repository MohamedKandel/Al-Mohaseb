using System;

namespace Al_Mohaseb_API.Models.DTO;

public class ValidityModel
{
    public bool IsValid { get; set; }
    public string? message { get; set; }
    public string? Phone { get; set; }
}