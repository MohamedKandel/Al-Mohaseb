using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notifications>
{
    public void Configure(EntityTypeBuilder<Notifications> builder)
    {
        builder.ToTable("Notifications");

        builder.HasKey(n => n.NotificiationId);

        builder.Property(n => n.NotificationTitle)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(n => n.NotificationMsg)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(n => n.ReviewId)
            .HasColumnType("int");             // nullable (int?)

        builder.Property(n => n.IsRead)
            .HasDefaultValue(false);

        builder.Property(n => n.CreatedAt)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasOne(n => n.Review)
            .WithOne(r => r.Notification)
            .HasForeignKey<Notifications>(n => n.ReviewId)
            .IsRequired(false)
            .HasConstraintName("fk_Notification_Review_Id")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
