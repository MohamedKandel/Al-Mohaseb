using System;

namespace Al_Mohaseb_API.Models.DTO.Dcouments;

public class ServiceDocument
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsMandatory { get; set; }
    public bool IsActive { get; set; }
}