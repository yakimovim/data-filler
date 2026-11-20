using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataFiller.Tests.WithExplicitForeignKeys.Storage
{
  public class Order
  {
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateTimeOffset Date { get; set; }

    public List<OrderItem> Items { get; set; } = new();
  }
}
