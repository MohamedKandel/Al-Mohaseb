using System;

namespace Al_Mohaseb_API.Models.DTO;

public class ReadRequestModel
{
    public int Id { get; set; }
    public string OrderCode { get; set; } = string.Empty;
}