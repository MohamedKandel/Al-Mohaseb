using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class CustomerOrdersViewConfiguration : IEntityTypeConfiguration<CustomerOrdersView>
{
    public void Configure(EntityTypeBuilder<CustomerOrdersView> builder)
    {
        builder.HasNoKey();
        builder.ToView("CstOrders"); // use the real view name in your database
    }
}