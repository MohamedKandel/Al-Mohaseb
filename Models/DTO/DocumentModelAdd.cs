using System;

namespace Al_Mohaseb_API.Models.DTO;

public class DocumentModelAdd
{
    public int ServiceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsMandatory { get; set; }
    public bool IsValid { get; set; }
}