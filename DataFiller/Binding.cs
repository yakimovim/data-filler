using System;

namespace DataFiller;

public interface IBinding
{
  object? GetBoundObject();
}

public interface IBinding<out TResultType> : IBinding
{
  TResultType GetValue();
}

internal class Binding<TBoundObject, TResultType> : IBinding<TResultType>
{
  private readonly Func<TBoundObject> _boundObjectProvider;
  private readonly Func<TBoundObject, TResultType> _resultGetter;

  private bool _boundObjectObtained = false;
  private TBoundObject? _boundObject;

  public Binding(
    Func<TBoundObject> boundObjectProvider,
    Func<TBoundObject, TResultType> resultGetter
    )
  {
    _boundObjectProvider = boundObjectProvider ?? throw new ArgumentNullException(nameof(boundObjectProvider));
    _resultGetter = resultGetter ?? throw new ArgumentNullException(nameof(resultGetter));
  }

  public TBoundObject GetBoundObject()
  {
    if (!_boundObjectObtained)
    {
#pragma warning disable S2551
      lock (this)
      {
        if (!_boundObjectObtained)
        {
          _boundObject = _boundObjectProvider();
          _boundObjectObtained = true;
        }
      }
#pragma warning restore S2551
    }

    return _boundObject!;
  }

  public TResultType GetValue()
  {
    return _resultGetter(GetBoundObject());
  }

  object? IBinding.GetBoundObject() => GetBoundObject();
}
