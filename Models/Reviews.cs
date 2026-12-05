namespace Al_Mohaseb_API.Models;

public class Reviews
{
    public int Id { get; set; }
    public string CustomerId { get; set; } = string.Empty;       // NOT NULL
    public ReviewType ReviewType { get; set; }
    public int? LocationId { get; set; }                         // NULL in DB
    public int? ServiceId { get; set; }                          // NULL in DB
    public decimal Rate { get; set; }
    public string CustomerName { get; set; } = string.Empty;     // NOT NULL
    public string? CompanyName { get; set; }                     // NULL in DB
    public string Comment { get; set; } = string.Empty;          // NOT NULL
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Customer Customer { get; set; } = null!;              // required
    public Location? Location { get; set; }                      // only for ReviewType.Location
    public CatalogNode? Catalog { get; set; }                    // only for ReviewType.Service
    public Notifications? Notification { get; set; }
}
