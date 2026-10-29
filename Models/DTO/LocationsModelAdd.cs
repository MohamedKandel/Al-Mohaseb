using System;

namespace Al_Mohaseb_API.Models.DTO;

public class LocationsModelAdd
{
    public int Id { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string mapUrl { get; set; } = string.Empty;
}
