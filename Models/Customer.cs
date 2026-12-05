using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Al_Mohaseb_API.Models;

[Table("Customers")]
public class Customer
{
    [Key]
    [Column("AccountId")]
    public string AccountId { get; set; } = string.Empty;

    [Column("WhatsAppPhone")]
    public string WhatsAppPhone { get; set; } = string.Empty;

    [Column("IsSpam")]
    public bool IsSpam { get; set; }

    [Column("CountryId")]
    public int CountryId { get; set; }

    [Column("CityId")]
    public int CityId { get; set; }

    [ForeignKey(nameof(AccountId))]
    public Account Account { get; set; } = null!;

    [ForeignKey(nameof(CountryId))]
    public Country Country { get; set; } = null!;

    [ForeignKey(nameof(CityId))]
    public City City { get; set; } = null!;

    public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    public ICollection<RequestFile> RequestFiles { get; set; } = new List<RequestFile>();
    public ICollection<Reviews> Reviews { get; set; } = new List<Reviews>();
}
