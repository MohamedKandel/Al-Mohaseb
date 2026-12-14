using System;

namespace Al_Mohaseb_API.Models.DTO;

public class CatalogNodeModel
{
    public int? ParentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public CatalogNodeType NodeType { get; set; }
    public decimal? Price { get; set; }
    public int? CurrencyId { get; set; }   // required when NodeType = 2 (Service)
    public IFormFile? Icon { get; set; }
}