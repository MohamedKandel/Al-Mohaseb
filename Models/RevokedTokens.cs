using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Al_Mohaseb_API.Models;

public class RevokedTokens
{
    [Key]
    [Column("Jti")]
    public string Jti { get; set; } = string.Empty;
    [Column("AccountId")]
    public string AccountId { get; set; } = string.Empty;
    
    [ForeignKey(nameof(AccountId))]
    public Account? Account { get; set; } = null;

    [Column("ExpiresAt")]
    public DateTime ExpiresAt { get; set; }
    [Column("RevokedAt")]
    public DateTime RevokedAt { get; set; }
}