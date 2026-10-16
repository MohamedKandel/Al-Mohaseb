using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Documents>
{
    public void Configure(EntityTypeBuilder<Documents> builder)
    {
        builder.ToTable("Documents");

        builder.HasKey(d => d.Id).HasName("PK_Documents");

        builder.Property(d => d.Id)
            .ValueGeneratedOnAdd();

        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(150);

        // IsMandatory / IsValid: the DB default is 1, but it is intentionally NOT
        // mapped with HasDefaultValue(true). EF treats the CLR default (false) as
        // "not set", so a value of false would be silently replaced by the default.
        // The model initializes both to true instead, and EF always sends the value.
        builder.Property(d => d.IsMandatory).IsRequired();
        builder.Property(d => d.IsValid).IsRequired();

        // A document name is unique inside its service
        builder.HasIndex(d => new { d.ServiceId, d.Name })
            .IsUnique()
            .HasDatabaseName("UQ_Documents_ServiceId_DocumentName");

        builder.HasOne(d => d.Service)
            .WithMany(s => s.Documents)
            .HasForeignKey(d => d.ServiceId)
            .HasConstraintName("FK_Documents_Services_ServiceId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}