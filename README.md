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
        string id
        string name
    }
    ORDER {
        string id
        date orderDate
    }
    PRODUCT {
        string id
        string name
        float price
    }
    PRODUCT_CATEGORY {
        string id
        string name
    }
    ORDER_ITEM {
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
