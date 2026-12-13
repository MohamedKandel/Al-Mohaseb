using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currencies>
{
    public void Configure(EntityTypeBuilder<Currencies> builder)
    {
        builder.ToTable("Currency", "dbo");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
               .ValueGeneratedOnAdd();

        builder.Property(x => x.Currency)
               .HasColumnName("Currency")
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(x => x.CountryId)
               .IsRequired();

        builder.HasOne(x => x.Country)
               .WithMany()                           // or .WithMany(c => c.Currencies)
               .HasForeignKey(x => x.CountryId)
               .HasConstraintName("FK_Currency_Country")
               .OnDelete(DeleteBehavior.Cascade);
    }
}