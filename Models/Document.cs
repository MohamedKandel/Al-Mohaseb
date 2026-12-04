namespace Al_Mohaseb_API.Models;

/// <summary>
/// A document the customer must (or may) upload for a given service.
/// Maps to dbo.Documents.
/// </summary>
public class Document
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsMandatory { get; set; } = true;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public CatalogNode Service { get; set; } = null!;
    public ICollection<RequestFile> RequestFiles { get; set; } = new List<RequestFile>();
}
