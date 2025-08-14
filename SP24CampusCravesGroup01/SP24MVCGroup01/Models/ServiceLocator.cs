using Microsoft.Extensions.DependencyInjection;

namespace SP24MVCGroup01.Models
{
    public static class ServiceLocator
    {
        public static IServiceProvider Services { get; private set; } = default!;

        public static void Init(IServiceProvider services)
            => Services = services;

        public static T Get<T>() where T : notnull
            => Services.GetRequiredService<T>();
    }
}
