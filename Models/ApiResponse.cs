using System;
using Al_Mohaseb_API.Models.DTO;

namespace Al_Mohaseb_API.Models;

public class ApiResponse<T>
{
    public int code { get; set; }
    public string message { get; set; } = string.Empty;
    public IReadOnlyList<string>? errors { get; set; }
    public STATUS STATUS { get; set; }
    public T? data { get; set; }
    //public ValidityModel? validity { get; set; }
}