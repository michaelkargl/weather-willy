namespace WeatherWilly.Common.Configuration;

public interface IDisplayReadSettings
{
    TimeSpan MinSafeRenderInterval { get; }
}
