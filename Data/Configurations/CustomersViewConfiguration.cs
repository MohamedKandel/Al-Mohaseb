using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class CustomerViewConfiguration : IEntityTypeConfiguration<CustomerView>
{
    public void Configure(EntityTypeBuilder<CustomerView> builder)
    {
        builder.ToView("GetAllCustomers");
    }
}