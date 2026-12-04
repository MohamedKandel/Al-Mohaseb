using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class CatalogNodeConfiguration : IEntityTypeConfiguration<CatalogNode>
{
    public void Configure(EntityTypeBuilder<CatalogNode> builder)
    {
        builder.ToTable("CatalogNodes", t =>
        {
            t.HasCheckConstraint("CK_CatalogNodes_Type",
                "[NodeType] = 1 OR [NodeType] = 2");

            // Category => no price, Service => price required and >= 0
            t.HasCheckConstraint("CK_CatalogNodes_Price",
                "([NodeType] = 1 AND [Price] IS NULL) OR ([NodeType] = 2 AND [Price] IS NOT NULL AND [Price] >= 0)");
        });

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Id)
            .ValueGeneratedOnAdd();

        builder.Property(n => n.Name)
            .IsRequired()
            .HasMaxLength(200);          // NVARCHAR (Arabic)

        builder.Property(n => n.Description)
            .HasMaxLength(1000);

        builder.Property(n => n.NodeType)
            .HasColumnType("tinyint")
            .HasConversion<byte>();

        builder.Property(n => n.Price)
            .HasColumnType("decimal(18,2)");

        builder.Property(n => n.SortOrder)
            .HasDefaultValue(0);

        builder.Property(n => n.IsActive)
            .HasDefaultValue(true);

        builder.Property(n => n.Path)
            .HasMaxLength(500)
            .IsUnicode(false);

        builder.Property(n => n.CreatedAt)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(n => n.UpdatedAt)
            .HasColumnType("datetime2(7)");

        builder.HasIndex(n => new { n.ParentId, n.SortOrder })
            .HasDatabaseName("IX_CatalogNodes_Parent");

        // HasFilter(null): the DB index has no filter (EF would add "[ParentId] IS NOT NULL" by default)
        builder.HasIndex(n => new { n.ParentId, n.Name })
            .IsUnique()
            .HasFilter(null)
            .HasDatabaseName("UX_CatalogNodes_Parent_Name");

        builder.HasOne(n => n.Parent)
            .WithMany(n => n.Children)
            .HasForeignKey(n => n.ParentId)
            .HasConstraintName("FK_CatalogNodes_Parent")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
