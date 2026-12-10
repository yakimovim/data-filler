using DataFiller.Tests.WithoutExplicitForeignKeys.Storage;
using DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace DataFiller.Tests.WithoutExplicitForeignKeys;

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

  [Fact]
  public async Task OptionalForeignKey()
  {
    // Arrange

    var entity = _store.Create<ProductEntity>();

    entity.Price.Set(21);

    // Act

    await _store.ApplyAsync(_cancellationToken);

    // Assert

    entity.Should().NotBeNull();
    entity.Name.GetValue().Should().NotBeNullOrWhiteSpace();
    entity.Price.GetValue().Should().Be(21);
    entity.CategoryId.GetValue().Should().BeNull();
    entity.Id.GetValue().Should().BeGreaterThan(0);

    var product = await _db.Products.FindAsync([entity.Id.GetValue()], _cancellationToken);

    product.Should().NotBeNull();
    product.Name.Should().Be(entity.Name.GetValue());
    product.Price.Should().Be(entity.Price.GetValue());
    product.Category.Should().BeNull();
  }

  [Fact]
  public async Task OptionalForeignKey_Bound()
  {
    // Arrange

    ProductCategoryEntity foreignEntity = _store.Create<ProductCategoryEntity>();

    var entity = _store.Create<ProductEntity>();

    entity.CategoryId.Bind(foreignEntity);

    // Act

    await _store.ApplyAsync(_cancellationToken);

    // Assert

    entity.Should().NotBeNull();
    entity.CategoryId.GetValue().Should().NotBeNull();

    var product = await _db.Products.FindAsync([entity.Id.GetValue()], _cancellationToken);

    product.Should().NotBeNull();

    var productCategory = await _db.ProductCategories.FindAsync([entity.CategoryId.GetValue()], _cancellationToken);

    productCategory.Should().NotBeNull();
  }

  [Fact]
  public async Task RequiredForeignKey()
  {
    // Arrange

    var entity = _store.Create<OrderEntity>();

    DateTimeOffset now = new(2026, 11, 12, 0, 0, 0, TimeSpan.Zero);

    var fakeTimeProvider = _scope.ServiceProvider.GetRequiredService<FakeTimeProvider>();
    fakeTimeProvider.SetUtcNow(now);

    // Act

    await _store.ApplyAsync(_cancellationToken);

    // Assert

    entity.Should().NotBeNull();
    entity.CustomerId.GetValue().Should().BeGreaterThan(0);
    entity.Date.GetValue().Should().Be(now);

    var order = await _db.Orders.FindAsync([entity.Id.GetValue()], _cancellationToken);

    order.Should().NotBeNull();
    order.Customer!.Id.Should().Be(entity.CustomerId.GetValue());
    order.Date.Should().Be(entity.Date.GetValue());

    var customer = await _db.Customers.FindAsync([entity.CustomerId.GetValue()], _cancellationToken);

    customer.Should().NotBeNull();
  }

  [Fact]
  public async Task RequiredForeignKey_Bound()
  {
    // Arrange

    CustomerEntity foreignEntity = _store.Create<CustomerEntity>();

    var entity = _store.Create<OrderEntity>();

    entity.CustomerId.Bind(foreignEntity);

    // Act

    await _store.ApplyAsync(_cancellationToken);

    // Assert

    entity.Should().NotBeNull();
    entity.CustomerId.GetValue().Should().Be(foreignEntity.IdVar.GetValue());

    var order = await _db.Orders.FindAsync([entity.Id.GetValue()], _cancellationToken);

    order.Should().NotBeNull();

    var customer = await _db.Customers.FindAsync([entity.CustomerId.GetValue()], _cancellationToken);

    customer.Should().NotBeNull();
  }

  [Fact]
  public async Task Bind_ToNotExplicitlyAddedEntity()
  {
    // Arrange

    CustomerEntity foreignEntity = new();

    var entity = _store.Create<OrderEntity>();

    entity.CustomerId.Bind(foreignEntity);

    // Act

    await _store.ApplyAsync(_cancellationToken);

    // Assert

    entity.Should().NotBeNull();
    entity.CustomerId.GetValue().Should().Be(foreignEntity.IdVar.GetValue());

    var order = await _db.Orders.FindAsync([entity.Id.GetValue()], _cancellationToken);

    order.Should().NotBeNull();

    var customer = await _db.Customers.FindAsync([entity.CustomerId.GetValue()], _cancellationToken);

    customer.Should().NotBeNull();
  }

  [Fact]
  public async Task ManyEntitiesFromOne()
  {
    // Arrange

    var entity = _store.Create<OrderItemEntity>();

    // Act

    await _store.ApplyAsync(_cancellationToken);

    // Assert

    entity.Should().NotBeNull();

    var orderItem = await _db.OrderItems.FindAsync([entity.Id.GetValue()], _cancellationToken);

    orderItem.Should().NotBeNull();

    var product = orderItem.Product;

    product.Should().NotBeNull();

    var order = orderItem.Order;

    order.Should().NotBeNull();

    var customer = order.Customer;

    customer.Should().NotBeNull();
  }

  [Fact]
  public async Task ManyEntitiesFromOne_CleanAll()
  {
    // Arrange

    var entity = _store.Create<OrderItemEntity>();

    await _store.ApplyAsync(_cancellationToken);

    var orderItem = await _db.OrderItems.FindAsync([entity.Id.GetValue()], _cancellationToken);

    var product = orderItem!.Product;

    var order = orderItem.Order;

    var customer = order!.Customer;

    // Act

    await _store.CleanAsync(_cancellationToken);

    // Assert

    (await _db.OrderItems.AnyAsync(e => e.Id == entity.Id.GetValue(), _cancellationToken)).Should().BeFalse();
    (await _db.Products.AnyAsync(e => e.Id == product!.Id, _cancellationToken)).Should().BeFalse();
    (await _db.Orders.AnyAsync(e => e.Id == order.Id, _cancellationToken)).Should().BeFalse();
    (await _db.Customers.AnyAsync(e => e.Id == customer!.Id, _cancellationToken)).Should().BeFalse();
  }

  [Fact]
  public async Task SimpleProperties()
  {
    // Arrange

    var customerEntity = _store.Add(
      new CustomerEntity
      {
        Name = "Test",
      }
    );

    // Act

    await _store.ApplyAsync(_cancellationToken);

    // Assert

    var customer = await _db.Customers.FindAsync([customerEntity.Id], _cancellationToken);

    customer.Should().NotBeNull();
    customer.Name.Should().Be(customerEntity.Name);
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
