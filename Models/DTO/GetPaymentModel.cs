using System;

namespace Al_Mohaseb_API.Models.DTO;

public class GetPaymentModel
{
    public int Id { get; set; }
    public string Ipan { get; set; } = string.Empty;
    public string accountName { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public AccountTypeModel? AccountType { get; set; }
}