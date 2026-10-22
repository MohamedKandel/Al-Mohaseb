using System;

namespace Al_Mohaseb_API.Models.DTO;

public class RequestDataModel
{
    public int Id { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public decimal Price { get; set; }
    public decimal Deposit { get; set; }
    public decimal Remind { get; set; }
    public bool isPaidComplete { get; set; }
}
