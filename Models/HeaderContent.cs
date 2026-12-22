using System;

namespace Al_Mohaseb_API.Models;

public class HeaderContent
{
    public int Id { get; set; }
    public string Cover { get; set; } = string.Empty;
    public string title { get; set; } = string.Empty;
    public string description { get; set; } = string.Empty;
    public bool isValid { get; set; }
    public DateTime createdAt { get; set; }
}