using DataFiller.Tests.WithoutExplicitForeignKeys.Storage;
using DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;

namespace DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntityManagers;

internal class OrderItemEntityManager : EntityManager<OrderItemEntity>
{
  private readonly StorageContext _db;

  public OrderItemEntityManager(StorageContext db)
  {
    _db = db ?? throw new ArgumentNullException(nameof(db));
  }

  public override async Task InitializeAsync(OrderItemEntity entity, EntitiesInitializationContext context, CancellationToken cancellationToken)
  {
    entity.OrderId.BindIfNecessary(new OrderEntity());
    entity.ProductId.BindIfNecessary(new ProductEntity());
    entity.Quantity.SetIfNecessary(1);
  }

  public override async Task CreateAsync(OrderItemEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    var order = context.GetForBinding<Order>(entity.OrderId);
    var product = context.GetForBinding<Product>(entity.ProductId);

    OrderItem orderItem = new()
    {
      Order = order,
      Product = product,
      Quantity = entity.Quantity.GetValue(),
    };

    _db.OrderItems.Add(orderItem);

    context.Items[entity] = orderItem;
  }

  public override async Task CreatedAsync(OrderItemEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    var orderItem = context.Get<OrderItem>(entity);

    entity.Id.Set(orderItem!.Id);
  }

  public override async Task DeleteAsync(OrderItemEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    var orderItem = await _db.OrderItems.FindAsync([entity.Id.GetValue()], cancellationToken);

    if (orderItem != null) 
    {
      _db.OrderItems.Remove(orderItem);
    }
  }
}
