using System;
using System.ComponentModel.DataAnnotations;

namespace Al_Mohaseb_API.Models.DTO;

public class RequestModelAdd
{
    public int ServiceID { get; set; }
 
    // The InstaPay deposit receipt (always required)
    public IFormFile? InstaPay { get; set; }
 
    // Same order, same count: DocumentIDs[i] is the document that Documents[i] fulfils
    public List<int> DocumentIDs { get; set; } = new List<int>();
    public List<IFormFile> Documents { get; set; } = new List<IFormFile>();
}