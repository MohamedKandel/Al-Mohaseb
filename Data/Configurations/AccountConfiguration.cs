using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(a => a.Id).HasName("PK_Accounts");

        // String key generated in code (not IDENTITY)
        builder.Property(a => a.Id)
            .HasMaxLength(20)
            .IsUnicode(false)
            .ValueGeneratedNever();

        builder.Property(a => a.FullName)
            .IsRequired()
            .HasMaxLength(200); // NVARCHAR

        builder.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.Property(a => a.Password)
            .IsRequired()
            .HasMaxLength(255)
            .IsUnicode(false);

        builder.Property(a => a.OTP)
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.Property(a => a.OTPExpiresAt)
            .HasColumnType("datetime2(3)");

        builder.Property(a => a.CreatedAt)
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(a => a.IsActive)
            .HasDefaultValue(false);

        builder.HasIndex(a => a.Email)
            .IsUnique()
            .HasDatabaseName("UQ_Accounts_Email");

        builder.HasIndex(a => a.RoleId)
            .HasDatabaseName("IX_Accounts_RoleId");

        builder.HasOne(a => a.Role)
            .WithMany(r => r.Accounts)
            .HasForeignKey(a => a.RoleId)
            .HasConstraintName("FK_Accounts_Roles_RoleId")
            .OnDelete(DeleteBehavior.Restrict);

        // Account (1) -> RevokedTokens (many)
        builder.HasMany(a => a.RevokedTokens)
            .WithOne(r => r.Account)
            .HasForeignKey(r => r.AccountId)
            .HasConstraintName("FK_RevokedTokens_Accounts_AccountId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}