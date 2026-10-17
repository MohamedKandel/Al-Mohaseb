using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Al_Mohaseb_API.Models;

[Table("Services")]
public class Service
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }

    [Column("CategoryId")]
    public int CategoryId { get; set; }

    [Column("ServiceName")]
    public string Name { get; set; } = string.Empty;

    [Column("Thumbnail")]
    public byte[]? Thumbnail { get; set; }

    [Column("ContentType")]
    public string ContentType { get; set; } = string.Empty;

    [Column("Description")]
    public string Description { get; set; } = string.Empty;

    [Column("Price")]
    public decimal Price { get; set; }

    [Column("DepositAmount")]
    public decimal Deposit { get; set; }

    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey(nameof(CategoryId))]
    public Category? Category { get; set; } = null;

    public ICollection<Documents> Documents { get; set; } = new List<Documents>();

    public ICollection<Request> Requests { get; set; } = new List<Request>();
}