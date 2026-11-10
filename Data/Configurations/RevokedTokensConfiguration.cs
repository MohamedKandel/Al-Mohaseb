using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class RevokedTokensConfiguration : IEntityTypeConfiguration<RevokedTokens>
{
    public void Configure(EntityTypeBuilder<RevokedTokens> builder)
    {
        builder.ToTable("RevokedTokens");

        builder.HasKey(r => r.Jti).HasName("PK_RevokedTokens");

        builder.Property(x => x.Jti)
            .HasMaxLength(36)
            .IsUnicode(false)
            .ValueGeneratedNever();

        builder.Property(x => x.AccountId)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(x => x.ExpiresAt)
            .HasColumnType("datetime2(3)");

        builder.Property(x => x.RevokedAt)
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(x => x.ExpiresAt)
            .HasDatabaseName("IX_RevokedTokens_ExpiresAt");

        builder.HasIndex(x => x.AccountId)
            .HasDatabaseName("IX_RevokedTokens_AccountId");
    }
}