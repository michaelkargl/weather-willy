using Meadow.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace MeadowDesktopGtk.Ioc.Extensions;

internal static class ServiceProviderExtensions
{
    public static void LogDebug(this IServiceProvider serviceProvider, string message) => serviceProvider
        .GetRequiredService<Logger>()
        .Debug(message);
}