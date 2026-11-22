using Microsoft.EntityFrameworkCore;

namespace DataFiller.Tests.WithoutExplicitForeignKeys.Storage;

public class StorageContext : DbContext
{
  public DbSet<Customer> Customers { get; set; }
  public DbSet<ProductCategory> ProductCategories { get; set; }
  public DbSet<Product> Products { get; set; }
  public DbSet<Order> Orders { get; set; }
  public DbSet<OrderItem> OrderItems { get; set; }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder
      .UseSqlite("Data Source=testWithoutExplicitForeignKeys.db")
      .LogTo(Console.WriteLine);
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Customer>()
      .HasMany(c => c.Orders)
      .WithOne(o => o.Customer)
      .HasForeignKey("CustomerId")
      .IsRequired();

    modelBuilder.Entity<ProductCategory>()
      .HasMany(c => c.Products)
      .WithOne(p => p.Category)
      .HasForeignKey("CategoryId")
      .IsRequired(false)
      .OnDelete(DeleteBehavior.SetNull);

    modelBuilder.Entity<Order>()
      .HasMany(o => o.Items)
      .WithOne(i => i.Order)
      .HasForeignKey("OrderId")
      .IsRequired();

    modelBuilder.Entity<OrderItem>()
      .HasOne(o => o.Product)
      .WithOne()
      .HasForeignKey<OrderItem>("ProductId")
      .IsRequired();
  }
}
