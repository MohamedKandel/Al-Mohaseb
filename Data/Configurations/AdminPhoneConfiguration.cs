using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class AdminPhoneConfiguration : IEntityTypeConfiguration<AdminPhone>
{
    public void Configure(EntityTypeBuilder<AdminPhone> builder)
    {
        builder.ToTable("AdminPhones");

        builder.HasKey(p => p.Id).HasName("PK_AdminPhones");

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.Phone)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(p => p.PhoneName)
            .HasMaxLength(150);   // NVARCHAR (Arabic label)

        // The same number can't be added twice to the same contact record
        builder.HasIndex(p => new { p.ContactUsId, p.Phone })
            .IsUnique()
            .HasDatabaseName("UQ_AdminPhones_ContactUsId_Phone");

        // Phones belong to the contact record: deleting it deletes them
        builder.HasOne(p => p.ContactUs)
            .WithMany(c => c.AdminPhones)
            .HasForeignKey(p => p.ContactUsId)
            .HasConstraintName("FK_AdminPhones_ContactUs_ContactUsId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}