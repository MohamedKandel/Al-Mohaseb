using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("Cities");

        builder.HasKey(c => c.Id).HasName("PK_Cities");

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.CityName)
            .IsRequired()
            .HasMaxLength(50);

        // A city name is unique inside its country
        builder.HasIndex(c => new { c.CountryId, c.CityName })
            .IsUnique()
            .HasDatabaseName("UQ_Cities_CountryId_CityName");

        builder.HasOne(c => c.Country)
            .WithMany(co => co.Cities)
            .HasForeignKey(c => c.CountryId)
            .HasConstraintName("FK_Cities_Countries_CountryId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}