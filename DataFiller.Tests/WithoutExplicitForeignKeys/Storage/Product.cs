using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataFiller.Tests.WithoutExplicitForeignKeys.Storage
{
  public class Product
  {
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ProductCategory? Category { get; set; }
    public decimal Price { get; set; }
  }
}
