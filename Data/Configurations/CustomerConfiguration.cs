using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        // PK and FK at the same time (one-to-one with Account)
        builder.HasKey(c => c.AccountId).HasName("PK_Customers");

        builder.Property(c => c.AccountId)
            .HasMaxLength(20)
            .IsUnicode(false)
            .ValueGeneratedNever();

        builder.Property(c => c.WhatsAppPhone)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(c => c.IsSpam)
            .HasDefaultValue(false);

        builder.HasIndex(c => c.CountryId)
            .HasDatabaseName("IX_Customers_CountryId");

        builder.HasIndex(c => c.CityId)
            .HasDatabaseName("IX_Customers_CityId");

        builder.HasOne(c => c.Account)
            .WithOne(a => a.Customer)
            .HasForeignKey<Customer>(c => c.AccountId)
            .HasConstraintName("FK_Customers_Accounts_AccountId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Country)
            .WithMany(co => co.Customers)
            .HasForeignKey(c => c.CountryId)
            .HasConstraintName("FK_Customers_Countries_CountryId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.City)
            .WithMany(ci => ci.Customers)
            .HasForeignKey(c => c.CityId)
            .HasConstraintName("FK_Customers_Cities_CityId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}