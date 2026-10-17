using System;

namespace Al_Mohaseb_API.Models.DTO;

public class UploadedDocument
{
    public int DocumentID { get; set; }
    public IFormFile? document { get; set; }
}