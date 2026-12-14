using System;
using System.Text.Json.Serialization;

namespace Al_Mohaseb_API.Models.DTO;

public class CatalogTreeNode
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public CatalogNodeType NodeType { get; set; }
    public bool isActive { get; set; }
    public int? ParentId { get; set; }

    // Services only: omitted from the JSON for categories
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? Price { get; set; }

    // The currency of Price (the customer's country currency, or a fallback)
    /*[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? CurrencyId { get; set; }*/

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Currency { get; set; }

    // Admin only: every price of the service, to manage them
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<ServicePriceDto>? Prices { get; set; }

    public string? IconUrl { get; set; }

    // Categories only (empty array when it has no children): omitted for services
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<CatalogTreeNode>? Children { get; set; }
}