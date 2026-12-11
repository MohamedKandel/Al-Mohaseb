using System;

namespace Al_Mohaseb_API.Models.DTO.Notification;

public class NotificationModel
{
    public int Id { get; set; }
    public string title { get; set; } = string.Empty;
    public string body { get; set; } = string.Empty;
    public bool isRead { get; set; }
    public DateTime createdAt { get; set; }
}