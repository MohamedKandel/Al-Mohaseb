using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using System;

namespace Al_Mohaseb_API.Models;

[Table("Accounts")]
public class Account
{
    [Key]
    [Column("Id")]
    public string Id { get; set; } = string.Empty;

    [Column("FullName")]
    public string FullName { get; set; } = string.Empty;

    [Column("Email")]
    public string Email { get; set; } = string.Empty;

    [Column("PasswordHash")]
    public string Password { get; set; } = string.Empty;

    [Column("OtpCode")]
    public string? OTP { get; set; }

    [Column("OtpExpiresAt")]
    public DateTime? OTPExpiresAt { get; set; }

    [Column("CreatedAt")]
    public DateTime CreatedAt { get; set; }

    [Column("IsActive")]
    public bool IsActive { get; set; }

    [Column("RoleId")]
    public int RoleId { get; set; }

    [ForeignKey(nameof(RoleId))]
    public Role? Role { get; set; } = null;

    public Customer? Customer { get; set; } = null;
    public ICollection<RevokedTokens> RevokedTokens { get; set; } = new List<RevokedTokens>();

    public DeviceToken? Token { get; set; } = null;
}