using System.ComponentModel.DataAnnotations;

namespace Al_Mohaseb_API.Models;

public class ContactUs
{
    [Key]
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string ContactText { get; set; } = string.Empty;
    public string? WorkingDays { get; set; }
    public string? WorkingTimes { get; set; }
    public string? ExtraNotes { get; set; }
    public string? FacebookUrl { get; set; }
    public string? XUrl { get; set; }
    public string? YoutubeUrl { get; set; }
    public string? WhatsAppUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<AdminPhone> AdminPhones { get; set; } = new List<AdminPhone>();
    public ICollection<Location> Locations { get; set; } = new List<Location>();
}