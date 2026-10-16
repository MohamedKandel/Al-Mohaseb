using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Services", t =>
        {
            t.HasCheckConstraint("CK_Services_Price", "[Price] >= 0");
            t.HasCheckConstraint("CK_Services_DepositAmount",
                "[DepositAmount] >= 0 AND [DepositAmount] <= [Price]");
        });

        builder.HasKey(s => s.Id).HasName("PK_Services");

        builder.Property(s => s.Id)
            .ValueGeneratedOnAdd();

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Thumbnail)
            .HasColumnType("varbinary(max)");

        builder.Property(s => s.ContentType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.Description)
            .HasColumnType("nvarchar(max)");

        builder.Property(s => s.Price)
            .HasPrecision(18, 2);

        builder.Property(s => s.Deposit)
            .HasPrecision(18, 2);

        builder.Property(s => s.CreatedAt)
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        // A service name is unique inside its category
        builder.HasIndex(s => new { s.CategoryId, s.Name })
            .IsUnique()
            .HasDatabaseName("UQ_Services_CategoryId_ServiceName");

        builder.HasOne(s => s.Category)
            .WithMany(c => c.Services)
            .HasForeignKey(s => s.CategoryId)
            .HasConstraintName("FK_Services_Categories_CategoryId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}