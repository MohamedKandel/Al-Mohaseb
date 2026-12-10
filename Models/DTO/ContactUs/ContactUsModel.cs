using System;

namespace Al_Mohaseb_API.Models.DTO;

public class ContactUsModel : ContactUsModelAdd
{
    public int Id { get; set; }
    public DateTime UpdatedAt { get; set; }
}
