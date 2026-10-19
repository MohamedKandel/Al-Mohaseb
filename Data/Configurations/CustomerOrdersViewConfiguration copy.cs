using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class OrdersViewConfiguration : IEntityTypeConfiguration<CustomerOrdersAdmin>
{
    public void Configure(EntityTypeBuilder<CustomerOrdersAdmin> builder)
    {
        builder.HasNoKey();
        builder.ToView("GetAllCustomerOrders");
    }
}