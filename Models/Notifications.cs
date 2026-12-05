namespace Al_Mohaseb_API.Models;

public class Notifications
{
    public int NotificiationId { get; set; }
    public string NotificationTitle { get; set; } = string.Empty;
    public string NotificationMsg { get; set; } = string.Empty;
    public int? ReviewId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Reviews? Review { get; set; }
}
