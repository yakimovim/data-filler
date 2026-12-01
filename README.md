# Data Filler

This is a NuGet package that simplifies creation of data in database for your integration tests.

## Introduction

Let's say you have the following simple structure of your database, usual for e-stores:

```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : places
    ORDER ||--|{ ORDER_ITEM : contains
    PRODUCT ||--o{ ORDER_ITEM : includes
    PRODUCT ||--o| PRODUCT_CATEGORY : has
    CUSTOMER {
        int id
        string name
    }
    ORDER {
        int id
        date orderDate
    }
    PRODUCT {
        int id
        string name
        float price
    }
    PRODUCT_CATEGORY {
        int id
        string name
    }
    ORDER_ITEM {
        int id
        int quantity
    }
```

What if you need some order item in the database for your integration tests? How will you do it? For example:

```cs
[Fact]
public async Task SomeTest()
{
  // Arrange

  using var db = new StorageContext();

  var orderItem = new OrderItem();

  db.OrderItems.Add(orderItem);

  await db.SaveChangesAsync(TestContext.Current.CancellationToken);

  // Act

  ...
}
```

Unfortunately it is not enough. Your order item can not exist without order. So you'll have to create an order too.

```cs
[Fact]
public async Task SomeTest()
{
  // Arrange

  using var db = new StorageContext();

  var order = new Order();

  db.OrderItems.Add(opder);

  var orderItem = new OrderItem {
    Order = order
  };

  db.OrderItems.Add(customer);

  await db.SaveChangesAsync(TestContext.Current.CancellationToken);

  // Act

  ...
}
```

But even this is not enough. Order item must reference some product. And order must reference some customer. You'll have to create them too. And you only wanted to have one order item, any valid order item.

What if you need to create order items in many tests? Of course, you will not copy-paste the same code everywhere. You'll create a helper method

```cs
public OrderItem CreateOrderItem() { ... }
```

What if you need to specify quantity for the order item?

```cs
public OrderItem CreateOrderItem(int quantity) { ... }
```

What about setting product? What about creation of order with several items? What about creation of order for specific customer? Your helper methods become more and more complex.

Data Filler presents slightly different approach, which helps you with solving these problems.

## Structure of Data Filler

Data Filler consists of three parts: entities, entity managers and store. Let's discuss all of them.

### Entities

Entities are classes corresponding to the structure of your database tables. They are similar to Entity Framework classes for database tables but instead of direct values they use so called variables.

Let's consider `Orders` database table:

```mermaid
erDiagram
    ORDER {
        int id
        int customerId
        date orderDate
    }
```

It can be represented with the following Data Filler entity:

```cs
internal class OrderEntity : IEntity
{
  public AutoVariable<long> Id { get; set; } = new();
  public Variable<long> CustomerId { get; set; } = new();
  public Variable<DateTimeOffset> Date { get; set; } = new();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return CustomerId;
    yield return Date;
  }
}
```

As you can see, there are two key differences between this entity and Entity Framework class:

```cs
public class Order
{
  [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  public long Id { get; set; }
  public Customer? Customer { get; set; } = null!;
  public DateTimeOffset Date { get; set; }
}
```

First of all, instead of simple types of properties

```cs
public long Id { get; set; }
```

we use variables:

```cs
public AutoVariable<long> Id { get; set; } = new();
```

We will discuss variables later.

And second, every Data Filler entity implements interface `IEntity`. It has single method `GetVariables` which must return all variables of your entity.

Although you may create any properties in your entity, we recommend to mimic closely the structure of your database table. It will allow you to create any content of the table.

### Entity managers

Entity describes structure of your database table. But who actually put data there? Entity managers are responsible for this. All entity managers must be descendants of `EntityManager<TEntity>`. For example:

```cs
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
    Order order = new()
    {
      CustomerId = entity.CustomerId.GetValue(),
      Date = entity.Date.GetValue(),
    };

    _db.Orders.Add(order);

    await _db.SaveChangesAsync(cancellationToken);

    entity.Id.Set(order.Id);
  }

  public override async Task DeleteAsync(OrderEntity entity, EntitiesDeletingContext context, CancellationToken cancellationToken)
  {
    var order = await _db.Orders.FindAsync([entity.Id.GetValue()], cancellationToken);

    if (order != null)
    {
      _db.Orders.Remove(order);

      await _db.SaveChangesAsync(cancellationToken);
    }
  }
}
```

Each entity manager has 3 main methods to implement. `InitializeAsync` is responsible for settings values of entity's variables if they were not set in your tests. `CreateAsync` is responsible for actually putting data in your database. And `DeleteAsync` is responsible for cleaning the entity data from the database during cleanup procedure. If you don't want to perform cleanup, just leave this method empty.

### Store

The only thing left to do is to connect entities and their managers. Here the store comes to play. Your store must inherit `Store` class. And here you must implement single method `GetEntityManager`:

```cs
internal class TestStore : Store
{
  private readonly IServiceProvider _serviceProvider;

  public TestStore(IServiceProvider serviceProvider)
  {
    _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
  }

  protected override EntityManager GetEntityManager(IEntity entity)
  {
    var entityType = entity.GetType();

    var genericEntityManagerType = typeof(EntityManager<>);

    var entityManagerType = genericEntityManagerType.MakeGenericType(entityType);

    return (EntityManager) _serviceProvider.GetRequiredService(entityManagerType);
  }
}
```

This method will be called for each entity placed in your store. For every entity you must return corresponding entity manager. It is up to you if you'll return new instance of entity manager for every entity or you'll use single instance of entity manager for all entities of the same type. It is also up to you how you create entity managers. Here we use dependency injection container, but any other method will do.

## Usage of Data Filler

Let's try to use Data Filler in tests. If our test needs order item, we can create it like this:

```cs
[Fact]
public async Task SomeTest()
{
  // Arrange

  using var store = new TestStore();

  var entity = store.Create<OrderItemEntity>();

  await _store.ApplyAsync(TestContext.Current.CancellationToken);

  var orderItemId = entity.Id.GetValue();

  // Act

  ...

  // Assert

  ...
}
```

That's it. You don't need to bother about creation of customer. Data Filler will create in for you. How Data Filler knows that customer must be created? Do you remember this line in `InitializeAsync` method of `OrderEntityManager`:

```cs
entity.CustomerId.BindIfNecessary(new CustomerEntity());
```

It does the magic.
