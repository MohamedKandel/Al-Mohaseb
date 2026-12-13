using System;

namespace Al_Mohaseb_API.Models;

public class Currencies
{
    public int Id { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int CountryId { get; set; }

    public Country Country { get; set; } = new Country();
    public ICollection<ServicesPrices> ServicesPrices { get; set; } = new List<ServicesPrices>();
}