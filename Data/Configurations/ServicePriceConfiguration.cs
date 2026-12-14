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

        // One service -> many prices (one per currency)
        builder.HasOne(x => x.Node)
               .WithMany(n => n.Prices)
               .HasForeignKey(x => x.ServiceID)
               .HasConstraintName("FK_Prices_Catalog")
               .OnDelete(DeleteBehavior.NoAction);

        // A service can have only one price per currency
        builder.HasIndex(x => new { x.ServiceID, x.CurrencyId })
               .IsUnique()
               .HasDatabaseName("UX_ServicePrices_Service_Currency");
    }
}