using WeatherWilly.Common.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WeatherWilly.Common.Weather;
using WeatherWilly.Common.UseCases;

namespace WeatherWilly.Common.IoC.Modules;

public class WeatherWillyIocModule : IIocModule
{
    public IIocModule Register(IServiceCollection serviceCollection)
    {
        serviceCollection
            .RegisterSettings<IWeatherApiReadSettings, WeatherApiSettings>()
            .AddSingleton<IWundergroundApi, Weather.WundergroundApi>()
            .AddSingleton<IWeatherWillyService, WeatherWillyService>();
        return this;
    }
}
