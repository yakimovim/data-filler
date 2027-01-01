namespace DataFiller;

public interface IKeyedEntity<out TKeyType>
{
  TKeyType GetKeyValue();
}
