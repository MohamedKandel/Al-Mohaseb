using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Al_Mohaseb_API.Models;

[Table("Documents")]
public class Documents
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }

    [Column("ServiceId")]
    public int ServiceId { get; set; }

    [Column("DocumentName")]
    public string Name { get; set; } = string.Empty;

    [Column("IsMandatory")]
    public bool IsMandatory { get; set; }

    [Column("IsValid")]
    public bool IsValid { get; set; }

    [ForeignKey(nameof(ServiceId))]
    public Service? Service { get; set; } = null;

    public ICollection<RequestDocument> RequestDocuments { get; set; } = new List<RequestDocument>();
}