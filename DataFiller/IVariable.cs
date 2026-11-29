namespace DataFiller;

public interface IVariable
{
  string? Name { get; }
  bool IsBound { get; }
  IBinding Binding { get; }
}

public interface IVariable<out TVariableType> : IVariable
{
  TVariableType GetValue();
}
