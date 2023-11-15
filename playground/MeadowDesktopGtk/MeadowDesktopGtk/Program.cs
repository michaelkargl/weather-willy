using Meadow;
using Meadow.Foundation.Displays;
using Meadow.Logging;
using Meadow.Pinouts;
using MeadowDesktopGtk.Display.Display;
using MeadowDesktopGtk.Ioc.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MeadowDesktopGtk;

// ReSharper disable once UnusedType.Global
public class MeadowApp : App<Linux<WSL2>>
{
    private GtkDisplay _display = null!;
    private IDisplayScene _displayScene = null!;
    private Logger _logger = null!;
    

    static async Task Main(string[] args)
    {
        await MeadowOS.Start(args);
    }

    public override Task Initialize()
    {
        var services = this.SetupIoc();
        this._display = services.GetRequiredService<GtkDisplay>();
        this._displayScene = services.GetRequiredService<IDisplayScene>();
        this._logger = services.GetRequiredService<Logger>();
        
        return base.Initialize();
    }

    public override Task Run()
    {
        this._logger.Info("Run...");
        this._logger.Info("Hello, Meadow.Linux GTK Display!");

        var settings = Resolver.App.Settings;
        this._logger.Info($"Found {settings.Count} settings: {string.Join(',', settings.Keys)}");
        this._displayScene.Render();

        this._display.Run();
        return base.Run();
    }
}