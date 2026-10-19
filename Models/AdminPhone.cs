namespace Al_Mohaseb_API.Models;

public class AdminPhone
{
    public int Id { get; set; }
    public int ContactUsId { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? PhoneName { get; set; }

    public ContactUs ContactUs { get; set; } = null!;
}