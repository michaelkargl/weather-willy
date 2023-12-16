using WeatherWilly.Common.Configuration;

namespace WeatherWilly.Common.Tests.Configuration
{
    public class DisplayTestSettings : IDisplayReadSettings
    {
        public TimeSpan MinSafeRenderInterval { get; set; }
    }
}