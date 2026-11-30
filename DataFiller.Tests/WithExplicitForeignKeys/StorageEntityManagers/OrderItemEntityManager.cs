using DataFiller.Tests.WithExplicitForeignKeys.Storage;
using DataFiller.Tests.WithExplicitForeignKeys.StorageEntities;

namespace DataFiller.Tests.WithExplicitForeignKeys.StorageEntityManagers;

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
    OrderItem orderItem = new()
    {
      OrderId = entity.OrderId.GetValue(),
      ProductId = entity.ProductId.GetValue(),
      Quantity = entity.Quantity.GetValue(),
    };

    _db.OrderItems.Add(orderItem);

    await _db.SaveChangesAsync(cancellationToken);

    entity.Id.Set(orderItem.Id);
  }

  public override async Task DeleteAsync(OrderItemEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    var orderItem = await _db.OrderItems.FindAsync([entity.Id.GetValue()], cancellationToken);

    if (orderItem != null) 
    {
      _db.OrderItems.Remove(orderItem);

      await _db.SaveChangesAsync(cancellationToken);
    }
  }
}
