using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Reviews>
{
    public void Configure(EntityTypeBuilder<Reviews> builder)
    {
        builder.ToTable("Reviews");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.CustomerId)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);                 // VARCHAR(20)

        builder.Property(r => r.ReviewType)
            .HasColumnType("tinyint")
            .HasConversion<byte>();

        builder.Property(r => r.LocationId)
            .HasColumnType("int");             // nullable (int?)

        builder.Property(r => r.ServiceId)
            .HasColumnType("int");             // nullable (int?)

        builder.Property(r => r.Rate)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(r => r.CreatedAt)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(r => r.CustomerName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(r => r.CompanyName)
            .HasMaxLength(150);

        builder.Property(r => r.Comment)
            .IsRequired()
            .HasMaxLength(100);                // NVARCHAR(100) in the DB

        builder.HasOne(r => r.Customer)
            .WithMany(c => c.Reviews)
            .HasForeignKey(r => r.CustomerId)
            .IsRequired()
            .HasConstraintName("fk_Review_Customer_AccountId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Location)
            .WithMany(l => l.Reviews)
            .HasForeignKey(r => r.LocationId)
            .IsRequired(false)
            .HasConstraintName("fk_Review_Locations_Id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Catalog)
            .WithMany(n => n.Reviews)
            .HasForeignKey(r => r.ServiceId)
            .IsRequired(false)
            .HasConstraintName("fk_Review_CatalogNodes_Id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
