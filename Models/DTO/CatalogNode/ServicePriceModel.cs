using System;

namespace Al_Mohaseb_API.Models.DTO;

/// <summary>Input: a price of a service in one currency.</summary>
public class ServicePriceModel
{
    public int CurrencyId { get; set; }
    public decimal Price { get; set; }
}

/// <summary>Output: a price with its currency name.</summary>
public class ServicePriceDto
{
    public int CurrencyId { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
