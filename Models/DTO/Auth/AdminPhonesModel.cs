using System;

namespace Al_Mohaseb_API.Models.DTO;

public class AdminPhonesModel
{
    public int Id { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}