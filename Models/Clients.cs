using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Al_Mohaseb_API.Models;

public class Clients
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }
    [Column("CompName")]
    public string Name { get; set; } = string.Empty;
    [Column("JobCat")]
    public string Description { get; set; } = string.Empty;
    [Column("Img")]
    public byte[]? Img { get; set; }
    [Column("ContentType")]
    public string? ContentType { get; set; } = string.Empty;
    [Column("isAvailable")]
    public bool isValid { get; set; }
    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; }
}