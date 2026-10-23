namespace DataFiller;

public interface IVariable
{
  bool IsBound { get; }
  IBinding Binding { get; }
}

public interface IVariable<out TVariableType> : IVariable
{
  TVariableType GetValue();
}
