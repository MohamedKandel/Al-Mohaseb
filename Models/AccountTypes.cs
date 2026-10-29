using System;

namespace Al_Mohaseb_API.Models;

public class AccountTypes
{
    public int Id { get; set; }
    public string AccountType { get; set; } = string.Empty;

    public ICollection<PaymentMethod> payments { get; set; } = new List<PaymentMethod>();
}