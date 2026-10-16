using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Al_Mohaseb_API.Models;

[Table("Roles")]
public class Role
{
    [Key]
    [Column("Id")]
    public int Id { get; set; }

    [Column("RoleName")]
    public string RoleName { get; set; }

    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}
