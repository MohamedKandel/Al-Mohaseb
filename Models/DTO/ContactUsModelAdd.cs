using System;

namespace Al_Mohaseb_API.Models.DTO;

public class ContactUsModelAdd
{
    public string Email { get; set; } = string.Empty;
    public string ContactText { get; set; } = string.Empty;
    public string? WorkingDays { get; set; }
    public string? WorkingTimes { get; set; }
    public string? ExtraNotes { get; set; }
    public string? FacebookUrl { get; set; }
    public string? XUrl { get; set; }
    public string? YoutubeUrl { get; set; }
    public string? WhatsAppUrl { get; set; }
    
    public List<AdminPhonesModel> Phones { get; set; } = new List<AdminPhonesModel>();
    public List<LocationsModelAdd> Locations { get; set; } = new List<LocationsModelAdd>();
}
