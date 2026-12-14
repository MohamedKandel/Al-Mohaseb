using System;

namespace Al_Mohaseb_API.Models.DTO;

public class CatalogNodeModel
{
    public int? ParentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public CatalogNodeType NodeType { get; set; }
    // Service only (NodeType = 2): one entry per currency
    public List<ServicePriceModel>? Prices { get; set; }
    public IFormFile? Icon { get; set; }
}