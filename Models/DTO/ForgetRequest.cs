using System;
using System.ComponentModel.DataAnnotations;

namespace Al_Mohaseb_API.Models.DTO;

public class ForgetRequest
{
    [EmailAddress]
    public string email { get; set; }
}