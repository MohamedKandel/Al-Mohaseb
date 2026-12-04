using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("Documents");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .ValueGeneratedOnAdd();

        builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(200);          // NVARCHAR (Arabic)

        builder.Property(d => d.IsMandatory)
            .HasDefaultValue(true);

        builder.Property(d => d.SortOrder)
            .HasDefaultValue(0);

        builder.Property(d => d.IsActive)
            .HasDefaultValue(true);

        builder.Property(d => d.CreatedAt)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(d => d.UpdatedAt)
            .HasColumnType("datetime2(7)");

        builder.HasIndex(d => new { d.ServiceId, d.SortOrder })
            .HasDatabaseName("IX_Documents_Service");

        // A service can't have two documents with the same name
        builder.HasIndex(d => new { d.ServiceId, d.Name })
            .IsUnique()
            .HasDatabaseName("UX_Documents_Service_Name");

        builder.HasOne(d => d.Service)
            .WithMany(n => n.Documents)
            .HasForeignKey(d => d.ServiceId)
            .HasConstraintName("FK_Documents_Service")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
