using System;

namespace Al_Mohaseb_API.Models.DTO;

public class HeaderModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IFormFile? Cover { get; set; }
}