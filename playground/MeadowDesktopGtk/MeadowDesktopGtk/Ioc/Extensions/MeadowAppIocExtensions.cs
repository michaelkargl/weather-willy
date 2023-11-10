using Meadow;
using Meadow.Foundation.Displays;
using Meadow.Foundation.Graphics;
using Meadow.Logging;
using MeadowDesktopGtk.Configuration;
using MeadowDesktopGtk.Display.Configuration;
using MeadowDesktopGtk.Display.Display;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.MinIoC;

namespace MeadowDesktopGtk.Ioc.Extensions;

internal static class MeadowAppIocExtensions
{
    // Be careful when reordering, a registration step might depend on parent registrations
    public static IServiceProvider SetupIoc(this MeadowApp app) => new Container()
        .RegisterConfiguration()
        .RegisterLogger()
        .RegisterGraphics();

    private static Container RegisterLogger(this Container container)
    {
        container.Register<Logger>(services =>
        {
            var config = services.GetRequiredService<IOptions<LoggerConfiguration>>().Value;

            var logger = Resolver.Log;
            logger.ShowTicks = config.ShowTicks;
            logger.LogLevel = config.LogLevel.Default;

            return logger;
        }).AsSingleton();
        container.LogDebug("Registered logger!");

        return container;
    }

    private static Container RegisterConfiguration(this Container container)
    {
        const string configFile = "./app.config.json";

        container.Register<IConfiguration>(() => new ConfigurationBuilder()
            .AddJsonFile(configFile)
            .AddInMemoryCollection(Resolver.App.Settings!)
            .Build()
        ).AsSingleton();

        container
            .RegisterOption<SceneConfiguration>()
            .RegisterOption<DisplayConfiguration>()
            .RegisterOption<LoggerConfiguration>("Logging");

        return container;
    }

    private static Container RegisterGraphics(this Container container)
    {
        container.LogDebug("Registering graphics...");
        container.Register<GtkDisplay>(serviceProvider =>
        {
            var config = serviceProvider.GetRequiredService<IOptions<DisplayConfiguration>>().Value;
            return new GtkDisplay(config.Width, config.Height, ColorMode.Format16bppRgb565);
        }).AsSingleton();
        container
            .Register<IGraphicsDisplay>(serviceProvider => serviceProvider.GetRequiredService<GtkDisplay>())
            .AsSingleton();
        container.Register<MicroGraphics>(serviceProvider => new MicroGraphics(
            serviceProvider.GetRequiredService<IGraphicsDisplay>()
        )).AsSingleton();

        container.LogDebug("Registering display scene...");
        container.Register<IDisplayScene, DisplayScene>().AsSingleton();

        return container;
    }
}