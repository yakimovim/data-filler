using DataFiller.Tests.Storage;
using DataFiller.Tests.StorageEntities;
using Microsoft.Extensions.DependencyInjection;

namespace DataFiller.Tests;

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

    var entity = _store.Create<ProductCategoryEntity>();

    // Act

    await _store.ApplyAsync(_cancellationToken);

    // Assert

    entity.Should().NotBeNull();
    entity.Name.GetValue().Should().NotBeNullOrWhiteSpace();
    entity.Id.GetValue().Should().BeGreaterThan(0);

    var productCategory = await _db.ProductCategories.FindAsync([entity.Id.GetValue()], _cancellationToken);

    productCategory.Should().NotBeNull();
    productCategory.Name.Should().Be(entity.Name.GetValue());
  }

  [Fact]
  public async Task DeleteSingleObject()
  {
    // Arrange

    var entity = _store.Create<ProductCategoryEntity>();

    await _store.ApplyAsync(_cancellationToken);

    entity.Should().NotBeNull();
    entity.Id.GetValue().Should().BeGreaterThan(0);

    // Act

    await _store.CleanAsync(_cancellationToken);

    // Assert

    var productCategory = await _db.ProductCategories.FindAsync([entity.Id.GetValue()], _cancellationToken);

    productCategory.Should().BeNull();
  }

  public ValueTask DisposeAsync()
  {
    return _scope.DisposeAsync();
  }

  public async ValueTask InitializeAsync()
  {
    _scope = Dependencies.Services.CreateAsyncScope();

    _store = _scope.ServiceProvider.GetRequiredService<TestStore>();

    _db = _scope.ServiceProvider.GetRequiredService<StorageContext>();

    _cancellationToken = TestContext.Current.CancellationToken;
  }
}
