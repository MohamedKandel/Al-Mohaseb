using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class RequestDocumentConfiguration : IEntityTypeConfiguration<RequestDocument>
{
    public void Configure(EntityTypeBuilder<RequestDocument> builder)
    {
        builder.ToTable("RequestDocuments", t =>
        {
            t.HasCheckConstraint("CK_RequestDocuments_ContentType",
                "[ContentType] IN ('image/jpeg', 'image/png', 'application/pdf')");
        });

        builder.HasKey(rd => rd.Id).HasName("PK_RequestDocuments");

        builder.Property(rd => rd.Id)
            .ValueGeneratedOnAdd();

        builder.Property(rd => rd.CustomerId)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(rd => rd.Content)
            .IsRequired()
            .HasColumnType("varbinary(max)");

        builder.Property(rd => rd.ContentType)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(rd => rd.CreatedAt)
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        // Each required document is uploaded once per request
        builder.HasIndex(rd => new { rd.RequestId, rd.DocumentId })
            .IsUnique()
            .HasDatabaseName("UQ_RequestDocuments_RequestId_DocumentId");

        builder.HasIndex(rd => rd.CustomerId)
            .HasDatabaseName("IX_RequestDocuments_CustomerId");

        builder.HasIndex(rd => rd.DocumentId)
            .HasDatabaseName("IX_RequestDocuments_DocumentId");

        builder.HasOne(rd => rd.Request)
            .WithMany(r => r.Documents)
            .HasForeignKey(rd => rd.RequestId)
            .HasConstraintName("FK_RequestDocuments_Requests_RequestId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(rd => rd.Customer)
            .WithMany(c => c.RequestDocuments)
            .HasForeignKey(rd => rd.CustomerId)
            .HasConstraintName("FK_RequestDocuments_Customers_CustomerId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(rd => rd.Document)
            .WithMany(d => d.RequestDocuments)
            .HasForeignKey(rd => rd.DocumentId)
            .HasConstraintName("FK_RequestDocuments_Documents_DocumentId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}