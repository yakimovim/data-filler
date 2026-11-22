using DataFiller.Tests.WithoutExplicitForeignKeys.Storage;
using DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntities;

namespace DataFiller.Tests.WithoutExplicitForeignKeys.StorageEntityManagers;

internal class OrderEntityManager : EntityManager<OrderEntity>
{
  private readonly StorageContext _db;
  private readonly TimeProvider _timeProvider;

  public OrderEntityManager(StorageContext db, TimeProvider timeProvider)
  {
    _db = db ?? throw new ArgumentNullException(nameof(db));
    _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
  }

  public override async Task InitializeAsync(OrderEntity entity, EntitiesInitializationContext context, CancellationToken cancellationToken)
  {
    entity.CustomerId.BindIfNecessary(new CustomerEntity());
    entity.Date.SetIfNecessary(_timeProvider.GetUtcNow());
  }

  public override async Task CreateAsync(OrderEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    var customer = context.GetForBinding<Customer>(entity.CustomerId);

    Order order = new()
    {
      Customer = customer,
      Date = entity.Date.GetValue(),
    };

    _db.Orders.Add(order);

    context.Items[entity] = order;
  }

  public override async Task CreatedAsync(OrderEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    var order = context.Get<Order>(entity);

    entity.Id.Set(order!.Id);
  }

  public override async Task DeleteAsync(OrderEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    var order = await _db.Orders.FindAsync([entity.Id.GetValue()], cancellationToken);

    if (order != null) 
    {
      _db.Orders.Remove(order);
    }
  }
}
