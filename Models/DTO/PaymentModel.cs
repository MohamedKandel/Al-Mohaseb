using System;

namespace Al_Mohaseb_API.Models.DTO;

public class PaymentModel
{
    public string Ipan { get; set; } = string.Empty;
    public string accountName { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}