using System;

namespace Al_Mohaseb_API.Models.DTO;

public class CustomerOrderResponse
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public string? ReceiptUrl { get; set; } = string.Empty;
    public string? RemainingUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Service { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Deposit { get; set; }
    public decimal Remind { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsSpam { get; set; }
    public List<DocumentsUploaded> Documents { get; set; } = new List<DocumentsUploaded>();
}