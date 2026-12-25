using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace DataFiller.Tests
{
  internal static class Dependencies
  {
    private readonly static object _lock = new object();

    private static IServiceProvider? _serviceProvider;

    public static IServiceProvider Services
    {
      get
      {
        if (_serviceProvider == null)
        {
          lock(_lock)
          {
            if (_serviceProvider == null)
            {
              _serviceProvider = RegisteredServices();
            }
          }
        }

        return _serviceProvider!;
      }
    }

    private static IServiceProvider? RegisteredServices()
    {
      var collection = new ServiceCollection();

      collection.AddScoped<FakeTimeProvider>();
      collection.AddScoped<TimeProvider>(services => services.GetRequiredService<FakeTimeProvider>());

      WithExplicitForeignKeys.Registrator.RegisteredServices(collection);
      WithoutExplicitForeignKeys.Registrator.RegisteredServices(collection);
      Loops.Registrator.RegisteredServices(collection);
      Generated.Registrator.RegisteredServices(collection);

      var serviceProvider = collection.BuildServiceProvider();

      WithExplicitForeignKeys.Registrator.InitializeServices(serviceProvider);
      WithoutExplicitForeignKeys.Registrator.InitializeServices(serviceProvider);
      Loops.Registrator.InitializeServices(serviceProvider);
      Generated.Registrator.InitializeServices(serviceProvider);

      return serviceProvider;
    }
  }
}
