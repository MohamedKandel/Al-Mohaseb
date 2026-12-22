using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class HeaderContentConfiguration : IEntityTypeConfiguration<HeaderContent>
{
    public void Configure(EntityTypeBuilder<HeaderContent> builder)
    {
        builder.ToTable("HeaderContent");
        
        builder.HasKey(h => h.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.title)
            .HasColumnName("title")
            .HasMaxLength(200);

        builder.Property(c => c.description)
            .HasColumnName("description")
            .HasMaxLength(1000);

        builder.Property(n => n.Cover)
            .HasMaxLength(500)
            .IsUnicode(false);
        
        builder.Property(c => c.isValid)
            .HasDefaultValue(true);

        builder.Property(c => c.createdAt)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("SYSUTCDATETIME()");
    }
}