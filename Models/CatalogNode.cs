namespace Al_Mohaseb_API.Models;

/// <summary>
/// Self-referencing catalog tree: a node is either a Category (folder) or a Service (leaf with a price).
/// </summary>
public class CatalogNode
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public CatalogNodeType NodeType { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Path { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public CatalogNode? Parent { get; set; }
    // Service only: one price per currency
    public ICollection<ServicesPrices> Prices { get; set; } = new List<ServicesPrices>();
    public ICollection<CatalogNode> Children { get; set; } = new List<CatalogNode>();

    // Only meaningful when NodeType == Service
    public ICollection<Document> Documents { get; set; } = new List<Document>();
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    public IEnumerable<Reviews> Reviews { get; set; } = null!;
}
