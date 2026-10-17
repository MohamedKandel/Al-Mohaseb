namespace Al_Mohaseb_API.Models;

public class RequestDocument
{
    public int Id { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public int RequestId { get; set; }
    public int DocumentId { get; set; }

    public byte[] Content { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Customer Customer { get; set; } = null!;
    public Request Request { get; set; } = null!;
    public Documents Document { get; set; } = null!;
}