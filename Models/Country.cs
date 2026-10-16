using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Al_Mohaseb_API.Models;

[Table("Countries")]
public class Country
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }

    [Column("CountryName")]
    public string CountryName { get; set; } = string.Empty;

    public ICollection<City> Cities { get; set; } = new List<City>();
    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
}
