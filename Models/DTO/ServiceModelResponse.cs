using System;

namespace Al_Mohaseb_API.Models.DTO;

public class ServiceModelResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int count { get; set; }
    public decimal Deposit { get; set; }
    public decimal Remind { get; set; }
    public List<DocumentModelResponse> Documents { get; set; } = new List<DocumentModelResponse>();
}