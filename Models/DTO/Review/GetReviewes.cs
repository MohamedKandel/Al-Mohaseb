using System;

namespace Al_Mohaseb_API.Models.DTO.Review;

public class GetReviewes
{
    public int Id { get; set; }
    public ReviewType ReviewType { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}