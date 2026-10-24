using System;

namespace Al_Mohaseb_API.Models.DTO;

public class AddClientModel
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IFormFile? Image { get; set; }
}