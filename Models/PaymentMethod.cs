using System;

namespace Al_Mohaseb_API.Models;

public class PaymentMethod
{
    public int Id { get; set; }
    public string Ipan { get; set; } = string.Empty;
    public string accountName { get; set; } = string.Empty;
    public string notes { get; set; } = string.Empty;
    public int AccType { get; set; }
    public AccountTypes? AccountTypes { get; set; }
}