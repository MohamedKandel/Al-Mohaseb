using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasKey(c => c.Id).HasName("PK_Categories");

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Thumbnail)
            .HasColumnType("varbinary(max)");
        
        builder.Property(c => c.ContentType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.IsValid)
            .HasColumnType("BIT");

        builder.Property(c => c.CreatedAt)
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(c => c.Name)
            .IsUnique()
            .HasDatabaseName("UQ_Categories_CategoryName");
    }
}