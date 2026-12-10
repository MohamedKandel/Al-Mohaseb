using System;

namespace Al_Mohaseb_API.Models.DTO.Dcouments;

public class AddDocument
{
    public int ServiceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsMandatory { get; set; }
}