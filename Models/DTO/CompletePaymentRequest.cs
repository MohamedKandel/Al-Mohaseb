using System;

namespace Al_Mohaseb_API.Models.DTO;

public class CompletePaymentRequest
{
    public int Id { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public IFormFile? Recipt { get; set; }
}