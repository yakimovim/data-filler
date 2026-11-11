using System;

namespace DataFiller;

public static class BindingExtensions
{
	public static void Bind<TVariableType, TBoundObjectType>(
		this BindableVariable<TVariableType> variable,
		Func<TBoundObjectType> getBoundObject,
		Func<TBoundObjectType, TVariableType> resultGetter)
	{
		if (variable is null)
		{
			throw new ArgumentNullException(nameof(variable));
		}

		if (getBoundObject is null)
		{
			throw new ArgumentNullException(nameof(getBoundObject));
		}

		if (resultGetter is null)
		{
			throw new ArgumentNullException(nameof(resultGetter));
		}

		variable.Bind(
			new Binding<TBoundObjectType, TVariableType>(
				getBoundObject,
				resultGetter
			)
		);
	}

	public static void Bind<TVariableType, TBoundObjectType>(
		this BindableVariable<TVariableType> variable,
		TBoundObjectType boundObject,
		Func<TBoundObjectType, TVariableType> resultGetter)
	{
		if (variable is null)
		{
			throw new ArgumentNullException(nameof(variable));
		}

		if (resultGetter is null)
		{
			throw new ArgumentNullException(nameof(resultGetter));
		}

		variable.Bind(
			new Binding<TBoundObjectType, TVariableType>(
				() => boundObject,
				resultGetter
			)
		);
	}

	public static void Bind<TVariableType, TBoundObjectType>(
		this BindableVariable<TVariableType> variable,
		Func<TBoundObjectType> getBoundObject)
		where TBoundObjectType : IKeyedEntity<TVariableType>
	{
		if (variable is null)
		{
			throw new ArgumentNullException(nameof(variable));
		}

		if (getBoundObject is null)
		{
			throw new ArgumentNullException(nameof(getBoundObject));
		}

		variable.Bind(
			new Binding<TBoundObjectType, TVariableType>(
				getBoundObject,
				(obj) => obj.GetKeyValue()
			)
		);
	}

  public static void Bind<TVariableType, TBoundObjectType>(
    this BindableVariable<Nullable<TVariableType>> variable,
    Func<TBoundObjectType> getBoundObject)
    where TVariableType : struct
    where TBoundObjectType : IKeyedEntity<TVariableType>
  {
    if (variable is null)
    {
      throw new ArgumentNullException(nameof(variable));
    }

    if (getBoundObject is null)
    {
      throw new ArgumentNullException(nameof(getBoundObject));
    }

    variable.Bind(
      new Binding<TBoundObjectType, Nullable<TVariableType>>(
        getBoundObject,
        (obj) => obj.GetKeyValue()
      )
    );
  }
  public static void Bind<TVariableType, TBoundObjectType>(
		this BindableVariable<TVariableType> variable,
		TBoundObjectType boundObject)
		where TBoundObjectType : IKeyedEntity<TVariableType>
	{
		if (variable is null)
		{
			throw new ArgumentNullException(nameof(variable));
		}

		if (boundObject is null)
		{
			throw new ArgumentNullException(nameof(boundObject));
		}

		variable.Bind(
			new Binding<TBoundObjectType, TVariableType>(
				() => boundObject,
				(obj) => obj.GetKeyValue()
			)
		);
	}

  public static void Bind<TVariableType, TBoundObjectType>(
    this BindableVariable<Nullable<TVariableType>> variable,
    TBoundObjectType boundObject)
    where TVariableType : struct
    where TBoundObjectType : IKeyedEntity<TVariableType>
  {
    if (variable is null)
    {
      throw new ArgumentNullException(nameof(variable));
    }

    if (boundObject is null)
    {
      throw new ArgumentNullException(nameof(boundObject));
    }

    variable.Bind(
      new Binding<TBoundObjectType, Nullable<TVariableType>>(
        () => boundObject,
        (obj) => obj.GetKeyValue()
      )
    );
  }

  public static void Bind<TVariableType>(
		this BindableVariable<TVariableType> variable,
		Func<TVariableType> resultGetter)
	{
		if (variable is null)
		{
			throw new ArgumentNullException(nameof(variable));
		}

		if (resultGetter is null)
		{
			throw new ArgumentNullException(nameof(resultGetter));
		}

		variable.Bind(
			new Binding<bool, TVariableType>(
				() => false,
				(_) => resultGetter()
			)
		);
	}

  public static void BindIfNecessary<TVariableType, TBoundObjectType>(
		this BindableVariable<TVariableType> variable,
		Func<TBoundObjectType> getBoundObject,
		Func<TBoundObjectType, TVariableType> resultGetter)
	{
		if (variable is null)
		{
			throw new ArgumentNullException(nameof(variable));
		}

		if (getBoundObject is null)
		{
			throw new ArgumentNullException(nameof(getBoundObject));
		}

		if (resultGetter is null)
		{
			throw new ArgumentNullException(nameof(resultGetter));
		}

		variable.BindIfNecessary(
			new Binding<TBoundObjectType, TVariableType>(
				getBoundObject,
				resultGetter
			)
		);
	}

	public static void BindIfNecessary<TVariableType, TBoundObjectType>(
		this BindableVariable<TVariableType> variable,
		TBoundObjectType boundObject,
		Func<TBoundObjectType, TVariableType> resultGetter)
	{
		if (variable is null)
		{
			throw new ArgumentNullException(nameof(variable));
		}

		if (resultGetter is null)
		{
			throw new ArgumentNullException(nameof(resultGetter));
		}

		variable.BindIfNecessary(
			new Binding<TBoundObjectType, TVariableType>(
				() => boundObject,
				resultGetter
			)
		);
	}

	public static void BindIfNecessary<TVariableType, TBoundObjectType>(
		this BindableVariable<TVariableType> variable,
		Func<TBoundObjectType> getBoundObject)
		where TBoundObjectType : IKeyedEntity<TVariableType>
	{
		if (variable is null)
		{
			throw new ArgumentNullException(nameof(variable));
		}

		if (getBoundObject is null)
		{
			throw new ArgumentNullException(nameof(getBoundObject));
		}

		variable.BindIfNecessary(
			new Binding<TBoundObjectType, TVariableType>(
				getBoundObject,
				(obj) => obj.GetKeyValue()
			)
		);
	}

  public static void BindIfNecessary<TVariableType, TBoundObjectType>(
    this BindableVariable<Nullable<TVariableType>> variable,
    Func<TBoundObjectType> getBoundObject)
    where TVariableType : struct
    where TBoundObjectType : IKeyedEntity<TVariableType>
  {
    if (variable is null)
    {
      throw new ArgumentNullException(nameof(variable));
    }

    if (getBoundObject is null)
    {
      throw new ArgumentNullException(nameof(getBoundObject));
    }

    variable.BindIfNecessary(
      new Binding<TBoundObjectType, Nullable<TVariableType>>(
        getBoundObject,
        (obj) => obj.GetKeyValue()
      )
    );
  }

  public static void BindIfNecessary<TVariableType, TBoundObjectType>(
		this BindableVariable<TVariableType> variable,
		TBoundObjectType boundObject)
		where TBoundObjectType : IKeyedEntity<TVariableType>
	{
		if (variable is null)
		{
			throw new ArgumentNullException(nameof(variable));
		}

		if (boundObject is null)
		{
			throw new ArgumentNullException(nameof(boundObject));
		}

		variable.BindIfNecessary(
			new Binding<TBoundObjectType, TVariableType>(
				() => boundObject,
				(obj) => obj.GetKeyValue()
			)
		);
	}

  public static void BindIfNecessary<TVariableType, TBoundObjectType>(
    this BindableVariable<Nullable<TVariableType>> variable,
    TBoundObjectType boundObject)
    where TVariableType : struct
    where TBoundObjectType : IKeyedEntity<TVariableType>
  {
    if (variable is null)
    {
      throw new ArgumentNullException(nameof(variable));
    }

    if (boundObject is null)
    {
      throw new ArgumentNullException(nameof(boundObject));
    }

    variable.BindIfNecessary(
      new Binding<TBoundObjectType, Nullable<TVariableType>>(
        () => boundObject,
        (obj) => obj.GetKeyValue()
      )
    );
  }
  public static void BindIfNecessary<TVariableType>(
		this BindableVariable<TVariableType> variable,
		Func<TVariableType> resultGetter)
	{
		if (variable is null)
		{
			throw new ArgumentNullException(nameof(variable));
		}

		if (resultGetter is null)
		{
			throw new ArgumentNullException(nameof(resultGetter));
		}

		variable.BindIfNecessary(
			new Binding<bool, TVariableType>(
				() => false,
				(_) => resultGetter()
			)
		);
	}
}
