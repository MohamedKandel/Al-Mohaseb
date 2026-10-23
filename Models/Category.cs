using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Al_Mohaseb_API.Models;

[Table("Categories")]
public class Category
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }
    
    [Column("CategoryName")]
    public string Name { get; set; } = string.Empty;

    [Column("Thumbnail")]
    public byte[]? Thumbnail { get; set; }

    [Column("ContentType")]
    public string ContentType { get; set; } = string.Empty;

    [Column("IsValid")]
    public bool IsValid { get; set; }

    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; }

    public ICollection<Service> Services { get; set; } = new List<Service>();
}
