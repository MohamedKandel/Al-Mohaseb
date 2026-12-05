namespace Al_Mohaseb_API.Models;

public class DeviceToken
{
    public int Id { get; set; }
    public string AccountId { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Account Account { get; set; } = null!;
}
