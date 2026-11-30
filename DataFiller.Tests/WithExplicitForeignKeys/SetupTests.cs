using DataFiller.Tests.WithExplicitForeignKeys.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace DataFiller.Tests.WithExplicitForeignKeys;

public class SetupTests
{
  [Fact]
  public async Task TestDatabaseModel_Simple()
  {
    await using var scope = Dependencies.Services.CreateAsyncScope();

    var db = scope.ServiceProvider.GetRequiredService<StorageContext>();

    var customer = new Customer { Name = "Ivan" };

    db.Customers.Add(customer);

    await db.SaveChangesAsync(TestContext.Current.CancellationToken);

    customer = db.Customers.FirstOrDefault(c => c.Name == "Ivan");

    customer.Should().NotBeNull();
  }

  [Fact]
  public async Task TestDatabaseModel_Complex()
  {
    await using var scope = Dependencies.Services.CreateAsyncScope();

    var db = scope.ServiceProvider.GetRequiredService<StorageContext>();

    var customer = new Customer { Name = "Ivan" };
    db.Customers.Add(customer);

    var productCategory = new ProductCategory { Name = "Food" };
    db.ProductCategories.Add(productCategory);

    var product = new Product { Name = "Banana", Price = 10, Category = productCategory };
    db.Products.Add(product);

    var order = new Order { Customer = customer, Date = DateTimeOffset.Now };
    db.Orders.Add(order);

    var orderItem = new OrderItem { Order = order, Product = product, Quantity = 5 };
    db.OrderItems.Add(orderItem);

    await db.SaveChangesAsync(TestContext.Current.CancellationToken);

    orderItem = await db.OrderItems.FindAsync([orderItem.Id], TestContext.Current.CancellationToken);

    orderItem.Should().NotBeNull();
  }
}
