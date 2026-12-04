using System;
using System.Reflection;
using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Mohaseb_API.Data;

public class AppDBContext : DbContext
{
    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }

    public DbSet<Account> Accounts { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Country> Countries { get; set; } = null!;
    public DbSet<City> Cities { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    /*public DbSet<Category> Categories { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Documents> Documents { get; set; }
    public DbSet<Request> Requests { get; set; }
    public DbSet<RequestDocument> RequestDocuments { get; set; }
    public DbSet<CustomerOrdersView> CstOrders { get; set; }
    public DbSet<CustomerOrdersAdmin> OrdersAdmin { get; set; }*/
    public DbSet<ContactUs> ContactUs { get; set; }
    public DbSet<AdminPhone> AdminPhones { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<CustomerView> CustomerViews { get; set; }
    public DbSet<Clients> Clients { get; set; }
    public DbSet<AccountTypes> AccountTypes { get; set; }
    public DbSet<RevokedTokens> RevokedTokens { get; set; }
    public DbSet<Validity> Validity { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}