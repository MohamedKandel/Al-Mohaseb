using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Al_Mohaseb_API.Models;

public class Validity
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }
    [Column("IsValid")]
    public bool IsValid { get; set; }
    [Column("message")]
    public string? message { get; set; }
    [Column("Phone")]
    public string? Phone { get; set; }
}