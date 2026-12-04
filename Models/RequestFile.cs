namespace Al_Mohaseb_API.Models;

/// <summary>
/// A file uploaded by the customer for one required document of one request.
/// Maps to dbo.RequestFiles (one file per Request + Document).
/// </summary>
public class RequestFile
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public int DocumentId { get; set; }
    public string FilePath { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ServiceRequest Request { get; set; } = null!;
    public Customer Customer { get; set; } = null!;
    public Document Document { get; set; } = null!;
}
