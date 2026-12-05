namespace Al_Mohaseb_API.Models;

public class Location
{
    public int Id { get; set; }
    public int ContactUsId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? AddressUrl { get; set; }

    public ContactUs ContactUs { get; set; } = null!;
    public IEnumerable<Reviews> Reviews { get; set; } = null!;
}