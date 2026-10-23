using DataFiller.Tests.Storage;
using Microsoft.Extensions.DependencyInjection;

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

      collection.AddDbContext<StorageContext>(ServiceLifetime.Scoped);

      return collection.BuildServiceProvider();
    }
  }
}
