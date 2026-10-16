using System;

namespace Al_Mohaseb_API.Models.DTO;

public class CategoryModelAdd
{
    public string Name { get; set; } = string.Empty;
    public IFormFile? Thumbnail { get; set; }
}