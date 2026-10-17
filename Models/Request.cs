namespace Al_Mohaseb_API.Models;

public class Request
{
    public int Id { get; set; }

    // Computed + persisted in the database ('ORD-000001'). Never set it in code.
    public string OrderCode { get; private set; } = string.Empty;

    public string CustomerId { get; set; } = string.Empty;
    public int ServiceId { get; set; }
    public bool IsRead { get; set; }

    public byte[] DepositReceipt { get; set; } = Array.Empty<byte>();
    public string DepositContentType { get; set; } = string.Empty;

    public byte[]? RemainingReceipt { get; set; }
    public string? RemainingContentType { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Customer Customer { get; set; } = null!;
    public Service Service { get; set; } = null!;
    public ICollection<RequestDocument> Documents { get; set; } = new List<RequestDocument>();
}