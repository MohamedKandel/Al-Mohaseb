using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("Countries");

        builder.HasKey(c => c.Id).HasName("PK_Countries");

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.CountryName)
            .IsRequired()
            .HasMaxLength(50); // NVARCHAR (Arabic names)

        builder.HasIndex(c => c.CountryName)
            .IsUnique()
            .HasDatabaseName("UQ_Countries_CountryName");
    }
}