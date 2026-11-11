using DataFiller.Tests.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace DataFiller.Tests;

public class SetupTests
{
  [Fact]
  public async Task TestDatabaseModel()
  {
    await using var scope = Dependencies.Services.CreateAsyncScope();

    var db = scope.ServiceProvider.GetRequiredService<StorageContext>();

    var customer = new Customer { Name = "Ivan" };

    db.Customers.Add(customer);

    await db.SaveChangesAsync(TestContext.Current.CancellationToken);

    customer = db.Customers.FirstOrDefault(c => c.Name == "Ivan");

    customer.Should().NotBeNull();
  }
}
