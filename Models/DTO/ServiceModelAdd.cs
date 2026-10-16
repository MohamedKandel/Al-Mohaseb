using System;

namespace Al_Mohaseb_API.Models.DTO;

public class ServiceModelAdd
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public IFormFile? Thumbnail { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Deposit { get; set; }
}