namespace DataFiller.Generation.Models;

internal record PropertyModel
{
  public PropertyModel(
    string type,
    string name
    )
  {
    Type = type;
    Name = name;
  }

  public string Type { get; }
  public string Name { get; }
}
