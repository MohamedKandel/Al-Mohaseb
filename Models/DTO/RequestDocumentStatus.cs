using System;

namespace Al_Mohaseb_API.Models.DTO;

public class RequestDocumentStatus
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsMandatory { get; set; }
    public bool IsUploaded { get; set; }
}