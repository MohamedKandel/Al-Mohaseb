using System;

namespace Al_Mohaseb_API.Models.DTO;

public class CategoryModelResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public ICollection<ServiceModelResponse> Services { get; set; } = new List<ServiceModelResponse>();
}