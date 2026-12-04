namespace Al_Mohaseb_API.Models;

/// <summary>
/// A customer's order for a service. Maps to dbo.ServiceRequests.
/// </summary>
public class ServiceRequest
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public int ServiceId { get; set; }
    public bool IsRead { get; set; }
    public string? DepositReceiptPath { get; set; }
    public string? RemainingReceiptPath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Customer Customer { get; set; } = null!;
    public CatalogNode Service { get; set; } = null!;
    public ICollection<RequestFile> Files { get; set; } = new List<RequestFile>();
}
