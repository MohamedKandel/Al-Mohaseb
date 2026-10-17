using System;

namespace Al_Mohaseb_API.Models;

public class CustomerOrdersView
{
    public string CustomerID { get; set; } = string.Empty;
    public int RequestID { get; set; }
    public int CategoryID { get; set; }
    public int ServiceID { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string Service { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool IsPaidComplete { get; set; }
}