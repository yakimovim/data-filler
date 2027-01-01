namespace DataFiller.Generation.Models;

internal record MarkerAttributeModel
{
  public bool SuppressKeyedEntityGeneration { get; set; } = false;
}
