using DataFiller.Tests.WithExplicitForeignKeys.StorageEntities;

namespace DataFiller.Tests;

public class VariableTests
{
  [Fact]
  public void IsSet_Initial()
  {
    // Arrange

    var variable = new Variable<int>();

    // Assert

    variable.IsSet.Should().BeFalse();
  }

  [Fact]
  public void IsBound_Initial()
  {
    // Arrange

    var variable = new Variable<int>();

    // Assert

    variable.IsBound.Should().BeFalse();
  }

  [Fact]
  public void Set()
  {
    // Arrange

    var variable = new Variable<int>();

    // Act

    variable.Set(7);

    // Assert

    variable.IsSet.Should().BeTrue();
    variable.IsBound.Should().BeFalse();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void Set_IfBound()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Bind(() => 1);

    // Act

    variable.Set(7);

    // Assert

    variable.IsSet.Should().BeTrue();
    variable.IsBound.Should().BeFalse();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void Set_IfSet()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Set(1);

    // Act

    variable.Set(7);

    // Assert

    variable.IsSet.Should().BeTrue();
    variable.IsBound.Should().BeFalse();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void SetIfNecessary_NotSetOrBound()
  {
    // Arrange

    var variable = new Variable<int>();

    // Act

    variable.SetIfNecessary(7);

    // Assert

    variable.IsSet.Should().BeTrue();
    variable.IsBound.Should().BeFalse();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void SetIfNecessary_IfBound()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Bind(() => 1);

    // Act

    variable.SetIfNecessary(7);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(1);
  }

  [Fact]
  public void SetIfNecessary_IfSet()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Set(1);

    // Act

    variable.SetIfNecessary(7);

    // Assert

    variable.IsSet.Should().BeTrue();
    variable.IsBound.Should().BeFalse();
    variable.GetValue().Should().Be(1);
  }

  [Fact]
  public void Bind_ByBinding()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.Bind(new Binding<KeyValuePair<int, int>, int>(() => boundObject, o => o.Value));

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(1);
  }

  [Fact]
  public void Bind_ByFunctions()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.Bind(() => boundObject, o => o.Value);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(1);
  }

  [Fact]
  public void Bind_ByBoundObject_AndResultGetter()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.Bind(boundObject, o => o.Value);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(1);
  }

  [Fact]
  public void Bind_ByOnlyResultGetter()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.Bind(() => boundObject.Value);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(1);
  }

  [Fact]
  public void Bind_ByKeyedEntity()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.Bind(boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(67);
  }

  [Fact]
  public void Bind_ByKeyedEntity_NullableVariable()
  {
    // Arrange

    var variable = new Variable<int?>();

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.Bind(boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(67);
  }

  [Fact]
  public void Bind_ByKeyedEntityProvider()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.Bind(() => boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(67);
  }

  [Fact]
  public void Bind_ByKeyedEntityProvider_NullableVariable()
  {
    // Arrange

    var variable = new Variable<int?>();

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.Bind(() => boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(67);
  }
  
  [Fact]
  public void BindIfNecessary_NotSetOrBound_ByBinding()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(new Binding<KeyValuePair<int, int>, int>(() => boundObject, o => o.Value));

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(1);
  }

  [Fact]
  public void BindIfNecessary_NotSetOrBound_ByFunctions()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(() => boundObject, o => o.Value);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(1);
  }

  [Fact]
  public void BindIfNecessary_NotSetOrBound_ByBoundObject_AndResultGetter()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(boundObject, o => o.Value);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(1);
  }

  [Fact]
  public void BindIfNecessary_NotSetOrBound_ByOnlyResultGetter()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(() => boundObject.Value);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(1);
  }

  [Fact]
  public void BindIfNecessary_NotSetOrBound_ByKeyedEntity()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.BindIfNecessary(boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(67);
  }

  [Fact]
  public void BindIfNecessary_NotSetOrBound_ByKeyedEntity_NullableVariable()
  {
    // Arrange

    var variable = new Variable<int?>();

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.BindIfNecessary(boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(67);
  }

  [Fact]
  public void BindIfNecessary_NotSetOrBound_ByKeyedEntityProvider()
  {
    // Arrange

    var variable = new Variable<int>();

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.BindIfNecessary(() => boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(67);
  }

  [Fact]
  public void BindIfNecessary_NotSetOrBound_ByKeyedEntityProvider_NullableVariable()
  {
    // Arrange

    var variable = new Variable<int?>();

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.BindIfNecessary(() => boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(67);
  }

  [Fact]
  public void BindIfNecessary_Set_ByBinding()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Set(7);

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(new Binding<KeyValuePair<int, int>, int>(() => boundObject, o => o.Value));

    // Assert

    variable.IsSet.Should().BeTrue();
    variable.IsBound.Should().BeFalse();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void BindIfNecessary_Set_ByFunctions()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Set(7);

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(() => boundObject, o => o.Value);

    // Assert

    variable.IsSet.Should().BeTrue();
    variable.IsBound.Should().BeFalse();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void BindIfNecessary_Set_ByBoundObject_AndResultGetter()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Set(7);

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(boundObject, o => o.Value);

    // Assert

    variable.IsSet.Should().BeTrue();
    variable.IsBound.Should().BeFalse();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void BindIfNecessary_Set_ByOnlyResultGetter()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Set(7);

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(() => boundObject.Value);

    // Assert

    variable.IsSet.Should().BeTrue();
    variable.IsBound.Should().BeFalse();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void BindIfNecessary_Set_ByKeyedEntity()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Set(7);

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.BindIfNecessary(boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeTrue();
    variable.IsBound.Should().BeFalse();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void BindIfNecessary_Set_ByKeyedEntityProvider()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Set(7);

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.BindIfNecessary(() => boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeTrue();
    variable.IsBound.Should().BeFalse();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void BindIfNecessary_Bound_ByBinding()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Bind(() => 7);

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(new Binding<KeyValuePair<int, int>, int>(() => boundObject, o => o.Value));

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void BindIfNecessary_Bound_ByFunctions()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Bind(() => 7);

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(() => boundObject, o => o.Value);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void BindIfNecessary_Bound_ByBoundObject_AndResultGetter()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Bind(() => 7);

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(boundObject, o => o.Value);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void BindIfNecessary_Bound_ByOnlyResultGetter()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Bind(() => 7);

    var boundObject = new KeyValuePair<int, int>(0, 1);

    // Act

    variable.BindIfNecessary(() => boundObject.Value);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void BindIfNecessary_Bound_ByKeyedEntity()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Bind(() => 7);

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.BindIfNecessary(boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void BindIfNecessary_Bound_ByKeyedEntityProvider()
  {
    // Arrange

    var variable = new Variable<int>();

    variable.Bind(() => 7);

    var boundObject = new ProductCategoryEntity();

    // Act

    variable.BindIfNecessary(() => boundObject);

    boundObject.Id.Set(67);

    // Assert

    variable.IsSet.Should().BeFalse();
    variable.IsBound.Should().BeTrue();
    variable.GetValue().Should().Be(7);
  }

  [Fact]
  public void GetValue_NonOptional_NotSetOrBound()
  {
    // Arrange

    var variable = new Variable<int>();

    // Act

    var action = () => variable.GetValue();

    // Assert

    action.Should().Throw<InvalidOperationException>();
  }

  [Fact]
  public void GetValue_Optional_NotSetOrBound()
  {
    // Arrange

    var variable = new OptionalVariable<int?>();

    // Assert

    variable.GetValue().Should().BeNull();
  }
}
