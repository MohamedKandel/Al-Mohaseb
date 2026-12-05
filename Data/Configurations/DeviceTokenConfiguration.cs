using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class DeviceTokenConfiguration : IEntityTypeConfiguration<DeviceToken>
{
    public void Configure(EntityTypeBuilder<DeviceToken> builder)
    {
        builder.ToTable("DeviceTokens");

        builder.HasKey(dt => dt.Id);

        builder.Property(dt => dt.AccountId)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);                 // VARCHAR(20)

        builder.Property(dt => dt.Token)
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(false);                 // VARCHAR(200)

        builder.Property(dt => dt.CreatedAt)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        // The DB has no unique constraint on AccountId, so an account can have many tokens (one per device)
        builder.HasIndex(dt => dt.AccountId)
        .IsUnique()
        .HasDatabaseName("UX_DeviceTokens_AccountId");

        builder.HasOne(dt => dt.Account)
            .WithOne(a => a.Token)
            .HasForeignKey<DeviceToken>(dt => dt.AccountId)
            .IsRequired()
            .HasConstraintName("fk_Tokens_Accounts_AccountId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
