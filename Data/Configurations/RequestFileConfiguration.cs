using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class RequestFileConfiguration : IEntityTypeConfiguration<RequestFile>
{
    public void Configure(EntityTypeBuilder<RequestFile> builder)
    {
        builder.ToTable("RequestFiles");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Id)
            .ValueGeneratedOnAdd();

        builder.Property(f => f.CustomerId)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(f => f.FilePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(f => f.OriginalFileName)
            .IsRequired()
            .HasMaxLength(260);

        builder.Property(f => f.CreatedAt)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(f => f.RequestId)
            .HasDatabaseName("IX_RequestFiles_Request");

        // One file per document per request
        builder.HasIndex(f => new { f.RequestId, f.DocumentId })
            .IsUnique()
            .HasDatabaseName("UX_RequestFiles_Request_Document");

        // Deleting a request deletes its files (the only cascade in this group)
        builder.HasOne(f => f.Request)
            .WithMany(r => r.Files)
            .HasForeignKey(f => f.RequestId)
            .HasConstraintName("FK_RequestFiles_Request")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(f => f.Customer)
            .WithMany(c => c.RequestFiles)
            .HasForeignKey(f => f.CustomerId)
            .HasConstraintName("FK_RequestFiles_Customer")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(f => f.Document)
            .WithMany(d => d.RequestFiles)
            .HasForeignKey(f => f.DocumentId)
            .HasConstraintName("FK_RequestFiles_Document")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
