using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class ServicePriceConfiguration : IEntityTypeConfiguration<ServicesPrices>
{
    public void Configure(EntityTypeBuilder<ServicesPrices> builder)
    {
        builder.ToTable("ServicePrices", "dbo");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Price)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        builder.Property(x => x.CurrencyId).IsRequired();

        builder.Property(x => x.ServiceID)
               .HasColumnName("ServiceID")
               .IsRequired();

        // Many prices -> one currency
        builder.HasOne(x => x.Currency)
               .WithMany(c => c.ServicesPrices)
               .HasForeignKey(x => x.CurrencyId)
               .HasConstraintName("FK_Prices_Currency")
               .OnDelete(DeleteBehavior.NoAction);

        // One service <-> one price
        builder.HasOne(x => x.Node)
               .WithOne(n => n.Price)
               .HasForeignKey<ServicesPrices>(x => x.ServiceID)   // dependent side must be explicit
               .HasConstraintName("FK_Prices_Catalog")
               .OnDelete(DeleteBehavior.NoAction);

        // Enforces "one price per service" in the database
        builder.HasIndex(x => x.ServiceID)
               .IsUnique()
               .HasDatabaseName("UX_ServicePrices_ServiceID");
    }
}