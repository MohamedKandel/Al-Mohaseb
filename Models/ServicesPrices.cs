using System;

namespace Al_Mohaseb_API.Models;

public class ServicesPrices
{
    public int Id { get; set; }
    public decimal Price { get; set; }
    public int CurrencyId { get; set; }
    public int ServiceID { get; set; }

    public Currencies Currency { get; set; } = new Currencies();
    public CatalogNode Node { get; set; } = new CatalogNode();
}