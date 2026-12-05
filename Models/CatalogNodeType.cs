namespace Al_Mohaseb_API.Models;

/// <summary>
/// Matches CatalogNodes.NodeType (tinyint) and CK_CatalogNodes_Type.
/// Category has no price; Service must have a price (CK_CatalogNodes_Price).
/// </summary>
public enum CatalogNodeType : byte
{
    // category has no price; service must have a price
    // category or superservice (service with children) are the same thing.
    Category = 1,
    Service = 2
}
