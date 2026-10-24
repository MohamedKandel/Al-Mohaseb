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
    public string RoleName { get; set; } = string.Empty;
    [Column("RoleAr")]
    public string RoleAr { get; set; } = string.Empty;

    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}
