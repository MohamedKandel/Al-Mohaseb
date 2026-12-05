using System;

namespace Al_Mohaseb_API.Models.DTO;

public class ReviewModel
{
    //public string CustomerId { get; set; } = string.Empty;
    public ReviewType ReviewType { get; set; }      // 1 = Location, 2 = Service
    public int? LocationId { get; set; }
    public int? ServiceId { get; set; }
    public decimal Rate { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string Comment { get; set; } = string.Empty;
}
