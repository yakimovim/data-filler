using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataFiller.Tests.WithExplicitForeignKeys.Storage
{
  public class Product
  {
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public ProductCategory? Category { get; set; }
    public decimal Price { get; set; }
  }
}
