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
    public DbSet<CatalogNode> CatalogNodes { get; set; } = null!;
    public DbSet<Document> Documents { get; set; } = null!;
    public DbSet<ServiceRequest> ServiceRequests { get; set; } = null!;
    public DbSet<RequestFile> RequestFiles { get; set; } = null!;
    public DbSet<ContactUs> ContactUs { get; set; }
    public DbSet<AdminPhone> AdminPhones { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<PaymentMethod> PaymentMethods { get; set; }
    public DbSet<CustomerView> CustomerViews { get; set; }
    public DbSet<Clients> Clients { get; set; }
    public DbSet<AccountTypes> AccountTypes { get; set; }
    public DbSet<RevokedTokens> RevokedTokens { get; set; }
    public DbSet<Validity> Validity { get; set; }
    public DbSet<DeviceToken> DeviceTokens { get; set; }
    public DbSet<Reviews> Reviews { get; set; }
    public DbSet<Notifications> Notifications { get; set; }
    public DbSet<Currencies> Currency { get; set; }
    public DbSet<ServicesPrices> ServicesPrices { get; set; }
    public DbSet<HeaderContent> HeaderContents { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}