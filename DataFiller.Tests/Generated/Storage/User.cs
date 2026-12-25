using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataFiller.Tests.Generated.Storage;

public class User
{
  [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
  public long Id { get; set; }
  public string Name { get; set; } = string.Empty;

  public long? ParentId { get; set; }
}
