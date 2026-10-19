using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("Locations");

        builder.HasKey(l => l.Id).HasName("PK_Locations");

        builder.Property(l => l.Id)
            .ValueGeneratedOnAdd();

        builder.Property(l => l.LocationName)
            .IsRequired()
            .HasMaxLength(100);   // NVARCHAR (Arabic)

        builder.Property(l => l.Address)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(l => l.AddressUrl)
            .HasMaxLength(200)
            .IsUnicode(false);

        // A location name is unique inside its contact record
        builder.HasIndex(l => new { l.ContactUsId, l.LocationName })
            .IsUnique()
            .HasDatabaseName("UQ_Locations_ContactUsId_LocationName");

        // Locations belong to the contact record: deleting it deletes them
        builder.HasOne(l => l.ContactUs)
            .WithMany(c => c.Locations)
            .HasForeignKey(l => l.ContactUsId)
            .HasConstraintName("FK_Locations_ContactUs_ContactUsId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}