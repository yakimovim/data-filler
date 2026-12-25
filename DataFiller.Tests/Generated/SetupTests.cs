using DataFiller.Tests.Generated.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace DataFiller.Tests.Generated;

public class SetupTests
{
  [Fact]
  public async Task TestDatabaseModel_Simple()
  {
    await using var scope = Dependencies.Services.CreateAsyncScope();

    var db = scope.ServiceProvider.GetRequiredService<StorageContext>();

    var user = new User { Name = "Ivan" };

    db.Users.Add(user);

    await db.SaveChangesAsync(TestContext.Current.CancellationToken);

    user = db.Users.FirstOrDefault(c => c.Name == "Ivan");

    user.Should().NotBeNull();
  }

  [Fact]
  public async Task TestDatabaseModel_Complex()
  {
    await using var scope = Dependencies.Services.CreateAsyncScope();

    var db = scope.ServiceProvider.GetRequiredService<StorageContext>();

    var user1 = new User { Name = "Ivan" };
    db.Users.Add(user1);

    await db.SaveChangesAsync(TestContext.Current.CancellationToken);

    var user2 = new User { Name = "Mikhail", ParentId = user1.Id };
    db.Users.Add(user2);

    await db.SaveChangesAsync(TestContext.Current.CancellationToken);

    user1 = await db.Users.FindAsync([user1.Id], TestContext.Current.CancellationToken);
    user1.Should().NotBeNull();

    user2 = await db.Users.FindAsync([user2.Id], TestContext.Current.CancellationToken);
    user2.Should().NotBeNull();
  }
}
