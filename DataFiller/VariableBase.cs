using System;

namespace DataFiller;

public abstract class VariableBase<TVariableType> : IVariable<TVariableType>
{
  protected TVariableType? _value = default;
  protected IBinding<TVariableType>? _binding = null;

  public bool IsSet { get; protected set; } = false;

  protected virtual bool IsOptional { get; } = false;

  public string? Name { get; protected set; }

  public bool IsBound { get; protected set; } = false;

  public IBinding Binding
  {
    get
    {
      if (!IsBound)
      {
        throw new InvalidOperationException("Variable is not bound");
      }

      return _binding!;
    }
  }

  protected VariableBase(string? name = null)
  {
    Name = name;
  }

  public virtual TVariableType GetValue()
  {
    if (IsSet)
    {
      return _value!;
    }

    if (IsBound)
    {
      return _binding!.GetValue();
    }

    if (IsOptional)
    {
      return default!;
    }

    throw new InvalidOperationException("Value of the variable is not set");
  }

  public void Set(TVariableType value)
  {
    _value = value;
    IsSet = true;
    _binding = null;
    IsBound = false;
  }

  public void SetIfNecessary(TVariableType value)
  {
    if (!IsSet && !IsBound)
    {
      Set(value);
    }
  }
}

public abstract class BindableVariable<TVariableType> : VariableBase<TVariableType>
{
  protected BindableVariable(string? name = null) : base(name) { }

  public void Bind(IBinding<TVariableType> binding)
  {
    if (binding is null)
    {
      throw new ArgumentNullException(nameof(binding));
    }

    _value = default;
    IsSet = false;
    _binding = binding;
    IsBound = true;
  }

  public void BindIfNecessary(IBinding<TVariableType> binding)
  {
    if (binding is null)
    {
      throw new ArgumentNullException(nameof(binding));
    }

    if (!IsSet && !IsBound)
    {
      Bind(binding);
    }
  }
}

public class AutoVariable<TVariableType> : VariableBase<TVariableType>
{
  public AutoVariable(string? name = null) : base(name) { }
}

public class Variable<TVariableType> : BindableVariable<TVariableType>
{
  public Variable(string? name = null) : base(name) { }
}

public class OptionalVariable<TVariableType> : BindableVariable<TVariableType>
{
  protected override bool IsOptional => true;

  public OptionalVariable(string? name = null) : base(name) { }
}
