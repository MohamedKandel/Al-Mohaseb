using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class ContactUsConfiguration : IEntityTypeConfiguration<ContactUs>
{
    public void Configure(EntityTypeBuilder<ContactUs> builder)
    {
        builder.ToTable("ContactUs");

        builder.HasKey(c => c.Id).HasName("PK_ContactUs");

        builder.Property(c => c.Id)
            .ValueGeneratedOnAdd();

        builder.Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(70)
            .IsUnicode(false);

        builder.Property(c => c.ContactText)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(c => c.WorkingDays).HasMaxLength(100);   // NVARCHAR (Arabic)
        builder.Property(c => c.WorkingTimes).HasMaxLength(100);
        builder.Property(c => c.ExtraNotes).HasMaxLength(150);

        builder.Property(c => c.FacebookUrl).HasMaxLength(200).IsUnicode(false);
        builder.Property(c => c.XUrl).HasMaxLength(200).IsUnicode(false);
        builder.Property(c => c.YoutubeUrl).HasMaxLength(200).IsUnicode(false);
        builder.Property(c => c.WhatsAppUrl).HasMaxLength(150).IsUnicode(false);

        builder.Property(c => c.CreatedAt)
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(c => c.UpdatedAt)
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("SYSUTCDATETIME()");
    }
}