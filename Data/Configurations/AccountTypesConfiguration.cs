using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class AccountTypesConfiguration : IEntityTypeConfiguration<AccountTypes>
{
    public void Configure(EntityTypeBuilder<AccountTypes> builder)
    {
        builder.ToTable("AccountTypes");

        builder.HasKey(ac => ac.Id).HasName("PK_AccountTypes");

        builder.Property(ac => ac.Id)
            .ValueGeneratedOnAdd();

        builder.Property(ac => ac.AccountType)
            .IsRequired()
            .HasMaxLength(50);
    }
}