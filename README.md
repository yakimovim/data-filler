![AppVeyor Build](https://img.shields.io/appveyor/build/IvanIakimov/data-filler?logo=AppVeyor)

![AppVeyor tests](https://img.shields.io/appveyor/tests/IvanIakimov/data-filler?logo=AppVeyor)

![NuGet Version](https://img.shields.io/nuget/v/DataFiller?logo=NuGet)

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

## Variables

Let's take a closer look at so called variable. When we create our entities we make properties with different types:

```cs
internal class ProductEntity : IEntity
{
  public AutoVariable<int> Id { get; set; } = new();
  public Variable<string> Name { get; set; } = new();
  public OptionalVariable<int?> CategoryId { get; set; } = new();
  public Variable<decimal> Price { get; set; } = new();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return Name;
    yield return CategoryId;
    yield return Price;
  }
}
```

These types are not just simple .NET types like we use for Entity Framework entities. Here we use different variable types: `AutoVariable<T>`, `Variable<T>` and `OptionalVariable<T>`. Let's discuss them.

In general we can say that all columns of database tables can be of three types. First of them is autoincremet columns. We never set values for these columns, database does it for us. Second type is usual columns that contain some values. We must set values for this columns when we create or update a record. And the third type is optional columns. We also may set values for these columns. But if we don't do it, these values will be NULL.

So use `AutoVariable<T>` for autoincrement columns, `Variable<T>` for non-nullable and `OptionalVariable<T>` for nullable columns.

All variables have `Set` and `SetIfNecessary` methods. They are used to set value of the variable. But `Set` methods sets the value unconditionally. `SetIfNecessary` sets value only if it was not already set. Usually you use `Set` methods in your tests and `SetIfNecessary` methods in `InitializeAsync` of your entity manager. `SetIfNecessary` makes sure you will not override the value you've set in test with default value from entity manager.

But there is one more way to set value of variable. I'm talking about binding.

<a id="binding"></a>

## Binding

In databases we can use concept of foreign keys. It means that the value of some column must be equal to the value of key column from some other table. In Data Filler we can express this relationship using binding. One can bind value of some variable with the value of another variable of another entity using `Bind` and `BindIfNecessary` methods. The difference between them is the same as between `Set` and `SetIfNecessary`. Usually you use `Bing` in tests and `BindIfNecessary` in entity managers.

The basic way to bind variable is the following:

```cs
productEntity.CategoryId.Bind(productCategoryEntity, x => x.Id.GetValue());
```

The first parameter is entity to which you want to bind. Second parameter explains how to get required value from the bond entity.

But there is a way to somplify this case. We usually use primary key of entity as a source of value from bound object. So all we need is to say how to get this primary key. In order to do it we must implement interface `IKeyedEntity<T>`:

```cs
internal class ProductCategoryEntity : IEntity, IKeyedEntity<int>
{
  public AutoVariable<int> Id { get; } = new();
  public Variable<string> Name { get; } = new();

  public int GetKeyValue() => Id.GetValue();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return Name;
  }
}
```

This interface defines single method `GetKeyValue`. If bound object implements this interface and if type returned by `GetKeyValue` method equals to the type of target variable, we can use simpler form of binding:

```cs
productEntity.CategoryId.Bind(productCategoryEntity);
```

After that Data Filler will take care about actual order of creation of your entities in the database.

One more thing about binding. We sad that in order to make your store now about entities you should use `Create` method:

```cs
var productEntity = store.Create<ProductEntity>();
```

or `Add` method:

```cs
var productEntity = new ProductEntity();

store.Add(productEntity);
```

But it is not necessary for entities which passed to binding methods:

```cs
var productCategoryEntity = new ProductCategoryEntity();

var productEntity = store.Create<ProductEntity>();
productEntity.Bind(productCategoryEntity);
```

Data Filler understands that all bound entities must be created as well.

## Usage of contexts

Entity Framework gives us several ways to express relations between different entities. On of them is through explicit foreign keys:

```cs
public class OrderItem
{
  [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  public int Id { get; set; }
  public long OrderId { get; set; } // Forein key to Order
  public int ProductId { get; set; } // Forein key to Product
  public int Quantity { get; set; }
}
```

But there is another possibility. One can use navigation properties without explicit foreign keys at all:

```cs
public class OrderItem
{
  [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  public int Id { get; set; }
  public Order? Order { get; set; } = null!;
  public Product? Product { get; set; } = null!;
  public int Quantity { get; set; }
}
```

In this case, we just configure our connections in the `OnModelCreating` method of`DbContext`:

```cs
modelBuilder.Entity<Order>()
  .HasMany(o => o.Items)
  .WithOne(i => i.Order)
  .HasForeignKey("OrderId")
  .IsRequired();

modelBuilder.Entity<OrderItem>()
  .HasOne(o => o.Product)
  .WithOne()
  .HasForeignKey<OrderItem>("ProductId")
  .IsRequired();
```

But here we have a problem. Our Data Filler entity mimics the structure of our database:

```cs
internal class OrderItemEntity : IEntity, IKeyedEntity<int>
{
  public AutoVariable<int> Id { get; set; } = new();
  public Variable<long> OrderId { get; set; } = new();
  public Variable<int> ProductId { get; set; } = new();
  public Variable<int> Quantity { get; set; } = new();

  public int GetKeyValue() => Id.GetValue();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return OrderId;
    yield return ProductId;
    yield return Quantity;
  }
}
```

Consider entity manager for this entity:

```cs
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
      Order = ...,
      Product = ...,
      Quantity = entity.Quantity.GetValue(),
    };

    _db.OrderItems.Add(orderItem);

    await _db.SaveChangesAsync(cancellationToken);

    entity.Id.Set(orderItem.Id);
  }

  ...
```

Where do we take values for `Product` and `Order` from? Here contexts come to help. Each method of `EntityManager<T>` has parameter `context`. These are objects and they have `Items` property of type `Hashtable`. We just need to put in this storage required items.

In our case, we need product and order Entity Framework items. We'll put them into the storage in the code of corresponding entity managers:

```cs
internal class ProductEntityManager : EntityManager<ProductEntity>
{
  public override async Task CreateAsync(ProductEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    Product product = new() { ... };

    _db.Products.Add(product);

    await _db.SaveChangesAsync(cancellationToken);

    context.Items[entity] = product;

    entity.Id.Set(product.Id);
  }
}

internal class OrderEntityManager : EntityManager<OrderEntity>
{
  public override async Task CreateAsync(OrderEntity entity, EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    Order order = new() { ... };

    _db.Orders.Add(order);

    await _db.SaveChangesAsync(cancellationToken);

    context.Items[entity] = order;

    entity.Id.Set(order.Id);
  }
}
```

Now we just can extract the stored values where we need them:

```cs
internal class OrderItemEntityManager : EntityManager<OrderItemEntity>
{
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

    await _db.SaveChangesAsync(cancellationToken);

    context.Items[entity] = orderItem;

    entity.Id.Set(orderItem.Id);
  }
}
```

Here we use `GetForBinding` helper method of context. It extracts from `Items` table specific value. The key for this value is the object bound to variable passed as a parameter to the `GetForBinding` method. Very roughly one may think that

```cs
var obj = context.GetForBinding<TType>(entity.Variable);
```

is the same as

```cs
var obj = (TType) context.Items[entity.Variable.Binding.GetBoundObject()];
```

## Single call of SaveChanges

As you can see, now every entity manager calls `SaveChangesAsync` in their `CreateAsync` method. But is it possible to create all required Entity Framework entities and call `SaveChangesAsync` only once? Yes, it is possible. But your Entity Framework entities must support navigation properties. Otherwise, they'll need values of foreign keys, and these values are accessible only after entities are saved into the database.

First of all, we'll remove `SaveChangesAsync` from `CreateAsync`:

```cs
internal class OrderItemEntityManager : EntityManager<OrderItemEntity>
{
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
}
```

Now we need to override one method of `Store` class:

```cs
internal class TestStore : Store
{
  private readonly IServiceProvider _serviceProvider;

  public TestStore(IServiceProvider serviceProvider)
  {
    _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
  }

  ...

  protected override async Task OnEntitiesCreatedAsync(EntitiesCreationContext context, CancellationToken cancellationToken)
  {
    var db = _serviceProvider.GetRequiredService<StorageContext>();

    await db.SaveChangesAsync(cancellationToken);
  }
}
```

Method `OnEntitiesCreatedAsync` will be called after all entity managers finished execution of `CreateAsync`. Now our `StorageContext` contains all newly created entities and they can be safely saved.

But this is not the end. As we have already mentioned, only after saving into database we have access to real values of autogenerated keys. And we must set them on our Data Filler entities. In order to do it, we override `CreatedAsync` methods of our entity managers:

```cs
internal class OrderItemEntityManager : EntityManager<OrderItemEntity>
{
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
}
```

Here we can get real value of primary key and store it into out `Id` variable.

## Lifecycle

As you can see, there are many methods you can override in entity managers and store itself. Let's consider in which order they are called.

We'll start with `ApplyAsync` method:

```mermaid
sequenceDiagram
  actor Client
  participant Store
  participant EntityManagers as Entity Managers
  Client->>Store: ApplyAsync
  Note over Store: OnEntitiesInitializingAsync
  Store->>EntityManagers: InitializeEntityAsync
  Note over Store: OnEntitiesInitializedAsync
  Note over Store: OnEntitiesCreatingAsync
  Store->>EntityManagers: CreateEntityAsync
  Note over Store: OnEntitiesCreatedAsync
  Store->>EntityManagers: CreatedEntityAsync
  Note over Store: OnAppliedAsync
  Store->>Client:
```

Now let's do the same for `CleanAsync` method:

```mermaid
sequenceDiagram
  actor Client
  participant Store
  participant EntityManagers as Entity Managers
  Client->>Store: CleanAsync
  Note over Store: OnEntitiesDeletingAsync
  Store->>EntityManagers: DeleteEntityAsync
  Note over Store: OnEntitiesDeletedAsync
  Store->>EntityManagers: DeletedEntityAsync
  Note over Store: OnCleanedAsync
  Store->>Client:
```

## Convenience properties

Usually we define our model this way:

```cs
internal class CustomerEntity : IEntity, IKeyedEntity<long>
{
  public AutoVariable<long> Id { get; set; } = new();
  public Variable<string> Name { get; set; } = new();

  public long GetKeyValue() => Id.GetValue();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return Id;
    yield return Name;
  }
}
```

And we use it in tests like this:

```cs
[Fact]
public void SomeTest()
{
  var customerEntity = new CustomerEntity();
  customerEntity.Name.Set("John");

  _store.Add(customerEntity);

  ...

  var customer = _db.Customers.Find(customerEntity.Id.GetValue());

  Assert.Equal(customerEntity.Name.GetValue(), customer.Name);
}
```

This usage of `Set` and `GetValue` methods looks a little bit awkward. But we can do better. Let's just define usual properties:

```cs
internal class CustomerEntity : IEntity, IKeyedEntity<long>
{
  public AutoVariable<long> IdVar { get; set; } = new();
  public Variable<string> NameVar { get; set; } = new();

  public long Id
  {
    get { return IdVar.GetValue(); }
  }

  public string Name
  {
    get { return NameVar.GetValue(); }
    set { NameVar.Set(value); }
  }

  public long GetKeyValue() => IdVar.GetValue();

  public IEnumerable<IVariable> GetVariables()
  {
    yield return IdVar;
    yield return NameVar;
  }
}
```

In this case, we can write our tests simpler:

```cs
[Fact]
public async Task SomeTest()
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
```

If you Data Filler entities and managers are in a separate assembly, you can even hide variables from your tests by making them internal. But in this case, you'll not be able to use [binding functionality](#binding).

## Acknowledgments

The idea of the package belongs to Aleksey Basmanov.

Icon for the package is taken from Flaticon:

<a href="https://www.flaticon.com/free-icons/database" title="database icons">Database icons created by The Chohans Brand - Flaticon</a>
