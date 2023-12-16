using Meadow.Logging;
using WeatherWilly.Common.Configuration;
using WeatherWilly.Common.Service;
using WeatherWilly.Common.Weather;

namespace WeatherWilly.Common.UseCases;

public interface IWeatherWillyService
{
    Task RunWeatherWillyCycleAsync();
}

public class WeatherWillyService : IWeatherWillyService
{
    private readonly Logger _logger;
    private readonly IDelayService _delayService;
    private readonly IWundergroundApi _weatherApi;
    private readonly IDisplayReadSettings _displaySettings;
    private readonly IWeatherApiReadSettings _weatherApiSettings;


    public WeatherWillyService(
        Logger logger,
        IWeatherApiReadSettings weatherApiOptions,
        IDisplayReadSettings displayOptions,
        IDelayService delayService,
        IWundergroundApi weatherApi
    )
    {
        this._logger = logger;
        this._delayService = delayService;
        this._weatherApi = weatherApi;
        this._weatherApiSettings = weatherApiOptions;
        this._displaySettings = displayOptions;
    }
    public async Task RunWeatherWillyCycleAsync()
    {
        this._logger.Info($"Invoking Weather willy cycle: {DateTime.UtcNow}!");

        var weather = await this._weatherApi.GetPersonalWeatherStationCurrentObservationAsync();
        
        this._logger.Info(weather?.Observations.FirstOrDefault()?.ToString() ?? "---");
        await SleepAsync();
    }

    private async Task SleepAsync()
    {
        // if the application re-renders more than this amount, the display will take damage
        var minSafeRenderInterval = this._displaySettings.MinSafeRenderInterval.TotalSeconds;

        var isInfiniteWait = minSafeRenderInterval < 0;
        var delaySeconds = isInfiniteWait
            ? TimeSpan.FromSeconds(-1)
            : TimeSpan.FromSeconds(Math.Max(
                    this._weatherApiSettings.UpdateInterval.TotalSeconds,
                    this._displaySettings.MinSafeRenderInterval.TotalSeconds
                ));
        await this._delayService.DelayAsync(delaySeconds);
    }
}