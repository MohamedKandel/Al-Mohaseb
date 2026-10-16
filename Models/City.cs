using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Al_Mohaseb_API.Models;

[Table("Cities")]
public class City
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }

    [Column("CountryId")]
    public int CountryId { get; set; }

    [Column("CityName")]
    [MaxLength(50)]
    public string CityName { get; set; } = string.Empty;

    [ForeignKey(nameof(CountryId))]
    public Country Country { get; set; } = null!;

    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
