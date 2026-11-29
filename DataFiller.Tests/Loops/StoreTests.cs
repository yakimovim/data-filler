using DataFiller.Tests.Loops.Storage;
using DataFiller.Tests.Loops.StorageEntities;
using Microsoft.Extensions.DependencyInjection;

namespace DataFiller.Tests.Loops;

public class StoreTests : IAsyncLifetime
{
  private AsyncServiceScope _scope;
  private TestStore _store;
  private StorageContext _db;
  private CancellationToken _cancellationToken;

  [Fact]
  public async Task CreateSingleObject()
  {
    // Arrange

    var entity = _store.Create<UserEntity>();

    // Act

    await _store.ApplyAsync(_cancellationToken);

    // Assert

    entity.Should().NotBeNull();
    entity.Name.GetValue().Should().NotBeNullOrWhiteSpace();
    entity.Id.GetValue().Should().BeGreaterThan(0);

    var user = await _db.Users.FindAsync([entity.Id.GetValue()], _cancellationToken);

    user.Should().NotBeNull();
    user.Name.Should().Be(entity.Name.GetValue());
    user.ParentId.Should().BeNull();
  }

  [Fact]
  public async Task CreateChainOfObjects()
  {
    // Arrange

    var entity1 = _store.Create<UserEntity>();
    var entity2 = _store.Create<UserEntity>();
    var entity3 = _store.Create<UserEntity>();

    entity3.ParentId.Bind(entity2);
    entity2.ParentId.Bind(entity1);

    // Act

    await _store.ApplyAsync(_cancellationToken);

    // Assert

    var user1 = await _db.Users.FindAsync([entity1.Id.GetValue()], _cancellationToken);
    var user2 = await _db.Users.FindAsync([entity2.Id.GetValue()], _cancellationToken);
    var user3 = await _db.Users.FindAsync([entity3.Id.GetValue()], _cancellationToken);

    user1.Should().NotBeNull();
    user2.Should().NotBeNull();
    user3.Should().NotBeNull();

    user1.ParentId.Should().BeNull();
    user2.ParentId.Should().Be(user1.Id);
    user3.ParentId.Should().Be(user2.Id );
  }

  [Fact]
  public async Task SelfLoop()
  {
    // Arrange

    var entity = _store.Create<UserEntity>();

    entity.ParentId.Bind(entity);

    // Act

    var action = async () => await _store.ApplyAsync(_cancellationToken);

    // Assert

    var assertion = await action.Should().ThrowAsync<EntitiesCycleException>();

    var exception = assertion.Subject.SingleOrDefault();

    exception.Should().NotBeNull();

    exception.CycleItems.Select(i => i.Entity).Should().BeEquivalentTo([entity, entity]);
    exception.CycleItems.Select(i => i.Variable).Should().BeEquivalentTo([entity.ParentId, entity.ParentId]);
  }

  [Fact]
  public async Task ShortLoop()
  {
    // Arrange

    var entity1 = _store.Create<UserEntity>();
    var entity2 = _store.Create<UserEntity>();

    entity2.ParentId.Bind(entity1);
    entity1.ParentId.Bind(entity2);

    // Act

    var action = async () => await _store.ApplyAsync(_cancellationToken);

    // Assert

    var assertion = await action.Should().ThrowAsync<EntitiesCycleException>();

    var exception = assertion.Subject.SingleOrDefault();

    exception.Should().NotBeNull();

    exception.CycleItems.Select(i => i.Entity).Should().BeEquivalentTo([entity1, entity2, entity1]);
    exception.CycleItems.Select(i => i.Variable).Should().BeEquivalentTo([entity1.ParentId, entity2.ParentId, entity1.ParentId]);
  }

  public async ValueTask InitializeAsync()
  {
    _scope = Dependencies.Services.CreateAsyncScope();

    _store = _scope.ServiceProvider.GetRequiredService<TestStore>();

    _db = _scope.ServiceProvider.GetRequiredService<StorageContext>();

    _cancellationToken = TestContext.Current.CancellationToken;
  }

  public ValueTask DisposeAsync()
  {
    GC.SuppressFinalize(this);

    return _scope.DisposeAsync();
  }
}
