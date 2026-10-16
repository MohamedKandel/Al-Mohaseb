using System;

namespace Al_Mohaseb_API.Models.DTO;

public class DocumentModelResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsMandatory { get; set; }
}