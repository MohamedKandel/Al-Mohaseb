using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class ValidityConfiguration : IEntityTypeConfiguration<Validity>
{
    public void Configure(EntityTypeBuilder<Validity> builder)
    {
        builder.ToTable("Validity");

        builder.HasKey(v => v.Id).HasName("PK_Validity");

        builder.Property(v => v.Id)
            .ValueGeneratedOnAdd();

        builder.Property(v => v.IsValid)
            .IsRequired();
        
        builder.Property(v => v.message)
            .HasMaxLength(500)
            .HasColumnType("nvarchar(100)");

        builder.Property(v => v.Phone)
            .HasMaxLength(20);
    }
}