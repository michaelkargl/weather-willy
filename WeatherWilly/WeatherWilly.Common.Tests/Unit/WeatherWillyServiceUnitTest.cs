using FluentAssertions;
using Meadow;
using Meadow.Logging;
using Meadow.Peripherals.Displays;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using Moq;
using WeatherWilly.Common.Configuration;
using WeatherWilly.Common.Service;
using WeatherWilly.Common.Tests.Configuration;
using WeatherWilly.Common.UseCases;
using WeatherWilly.Common.Weather;

namespace WeatherWilly.Common.Tests;

public class WeatherWillyServiceUnitTest
{
    private readonly WeatherWillyService _weatherWilly;
    private readonly Logger _logger;
    private readonly Mock<IDelayService> _delayServiceMock = new();
    private readonly Mock<IWundergroundApi> _weatherApiMock = new();
    private readonly WeatherApiTestSettings _weatherApiSettings = new();
    private readonly DisplayTestSettings _displaySettings = new();


    public WeatherWillyServiceUnitTest()
    {
        this._logger = new Logger(new ConsoleLogProvider());
        this._weatherWilly = new WeatherWillyService(
            this._logger,
            this._weatherApiSettings,
            this._displaySettings,
            this._delayServiceMock.Object,
            this._weatherApiMock.Object
        );

        this.SetupDelayServiceMock_DelayAsync();
        this.SetupWeatherApiMock_GetPersonalWeatherStationCurrentObservationAsync(
            new Weather.Models.ObservationResponseDto()
        );
        this.ConfigureWeatherApiSettings();
        this.ConfigureDisplaySettings();
    }

    [Theory]
    [InlineData(1, 2, 2)]
    [InlineData(2, 1, 2)]
    public async Task RunWeatherWillyCycle_WaitsAtLeastSafeDisplayRefreshRate(
        double displayRefreshRateSec,
        double weatherApiUpdateRateSec,
        double expectedDelaySec
    )
    {
        this.ConfigureWeatherApiSettings(s => s.UpdateInterval = TimeSpan.FromSeconds(weatherApiUpdateRateSec));
        this.ConfigureDisplaySettings(s => s.MinSafeRenderInterval = TimeSpan.FromSeconds(displayRefreshRateSec));
        var expectedDelay = TimeSpan.FromSeconds(expectedDelaySec);

        await this._weatherWilly.RunWeatherWillyCycleAsync();

        this._delayServiceMock.Verify(s => s.DelayAsync(
            It.Is<TimeSpan>(p => p.Equals(expectedDelay)),
            It.IsAny<CancellationToken>())
        );
    }

    private void SetupDelayServiceMock_DelayAsync() => this._delayServiceMock
        .Setup(s => s.DelayAsync(It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
        .Returns(Task.CompletedTask);

    private void SetupWeatherApiMock_GetPersonalWeatherStationCurrentObservationAsync(
        Weather.Models.ObservationResponseDto returnValue
    ) => this._weatherApiMock
        .Setup(w => w.GetPersonalWeatherStationCurrentObservationAsync(It.IsAny<CancellationToken>()))
        .Returns(Task.FromResult(returnValue));

    private void ConfigureWeatherApiSettings(Action<WeatherApiTestSettings>? configurator = null) => SetupSettings(
        this._weatherApiSettings,
        configurator
    );

    private void ConfigureDisplaySettings(Action<DisplayTestSettings>? configurator = null) => SetupSettings(
        this._displaySettings,
        configurator
    );


    private static void SetupSettings<TSetting>(
        TSetting settings,
        Action<TSetting>? configurator
    ) where TSetting : class, new()
    {
        if (configurator != null)
        {
            configurator(settings);
        }
    }
}