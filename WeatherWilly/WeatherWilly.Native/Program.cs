using Meadow;
using Meadow.Logging;
using Meadow.Pinouts;
using Microsoft.Extensions.DependencyInjection;
using WeatherWilly.Common.IoC.Modules;
using WeatherWilly.Common.UseCases;

public class MeadowApp : App<Linux<WSL2>>
{
    private Logger _logger = Resolver.Log;
    private IServiceProvider _serviceProvider;
    private IWeatherWillyService _weatherWilly;

    static async Task Main(string[] args)
    {
        await MeadowOS.Start(args);
    }

    public override async Task Initialize()
    {
        Resolver.Log.Info("Initialize...");
        this._serviceProvider = SetupIoc();
        this._weatherWilly = this._serviceProvider.GetRequiredService<IWeatherWillyService>();

        await base.Initialize();
    }

    private IServiceProvider SetupIoc()
    {
        Resolver.Log.Info("Initializing Ioc...");
        return new RootIocModule().Register(
            new CommonIocModule(),
            new WeatherWillyIocModule()
        ).Finalize();
    }

    public override async Task Run()
    {
        this._logger.Info("Run...");
        this._logger.Info("Hello, Meadow.Linux!");

        await this._weatherWilly.RunWeatherWillyCycleAsync();

        this._logger.Info("Done!");
        await base.Run();
    }
}