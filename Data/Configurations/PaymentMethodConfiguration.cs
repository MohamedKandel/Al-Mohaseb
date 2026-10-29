using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<PaymentMethod>
{
    public void Configure(EntityTypeBuilder<PaymentMethod> builder)
    {
        builder.ToTable("PaymentMethods");
        
        builder.HasKey(p => p.Id).HasName("PK_PaymentMethods");

        builder.HasOne(p => p.AccountTypes)
            .WithMany(ac => ac.payments)
            .HasForeignKey(p => p.AccType)
            .HasConstraintName("fk_PaymentMethods_AccountTypes")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.Ipan)
            .IsRequired()
            .HasColumnName("Ipan")
            .HasMaxLength(200);

        builder.Property(p => p.accountName)
            .IsRequired()
            .HasColumnName("accountName")
            .HasMaxLength(200);
        
        builder.Property(p => p.notes)
            .IsRequired(false)
            .HasColumnName("notes");

        builder.Property(p => p.AccType)
            .IsRequired(true)
            .HasColumnName("AccType");
    }
}