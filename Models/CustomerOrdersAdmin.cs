using System;

namespace Al_Mohaseb_API.Models;

public class CustomerOrdersAdmin
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public byte[]? Receipt { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public byte[]? RemainingReceipt { get; set; }
    public string RemainingContentType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Service { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Deposit { get; set; }
    public decimal Remind { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsSpam { get; set; }
}