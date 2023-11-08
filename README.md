# Weather Willy

A simple weather station UI with personality

## Description

> This is a work in progress!

**[Non functional requirements]**

- Configurability
  - The device is configurable (update thresholds, sleep intervals, api key, wifi credentials, rule set for willy images, adding/removing willy images)
- Efficiency
  - The device uses the given resources in such a way to not waste energy needlessly (goes to sleep while waiting for the next refresh iteration)

[Non functional requirements]: https://en.wikipedia.org/wiki/Non-functional_requirement

**Hard constraints**

1. The timeframe to the first release is christmas eve (2 months)
   * Reason: this is intended as a gift
1. The tech stack of choice is .NET with the [Meadow F7] microcontroller
   * The microcontroller is capable of .NET Standard v2.1
   * The time table is tough which means there is no room for extensive training on the job
   * The team knows the .NET stack very well and does not need to handle the intricacies of low level embedded C code
   * Meadow OS comes with APIs and libraries for handling most of the feature requirements out of the box
1. Microcontroller and display are alreay available     
   * [Waveshare E-Ink Display] with SPI (JST) Interface
     - Why black / white?
       - Color displays don't support partial refreshing while increasing full refresh times to 35 seconds. Updating the temperature every minute would mean having the display flash black and white for 50% of the time.
     - Why only 2.9inch
       - The display has partial refresh support while keeping full refresh times very low (2-3s).
       - The aspect ration enables us to render text at the bottom, leaving the top for graphics.
       - Going higher would only marginally increase screen space while introducing larger refresh times. Flashing times should be kept at a minimum.
    
**Weather information gathering**

1. The christmas release gathers _temperature_ and _humidity_ information using public APIs such as
   * [wunderground] to display data gathered from personal weather statinos (PWS)
   * Other online sources can be used such as [openweathermap], [weather.com], [weatherapi] to cover users without a PWS
1. After christmas, the focus lies on making the station _offline capable_ by gathering local measurements.

**Value refreshing**

1. The displayed data is refreshed every 2-5 minutes
1. The data must be displayed on the display in 2-3 seconds
   - This number may be higher if the values are updated without flashing the screen for extensive periods of time
1. To save energy, only areas of the display that have changed are to be redrawn to save energy.
   - Value thresholds may be defined to lessen the numbers of refreshes
     (example: `floor(Δtemp) >= 1 deg`)

**Power consumption**

* The entire project should be as energy efficient as possible.
* The project is _not_ to be powered using a cable connected power supply
   * For the christmas release, power over USB is enough
   * After that, either standard or a rechargeable batteries are to be used as a power supply
* The device is to be put into low-energy mode while it is waiting for the next refresh interval to prolonge battery time

## Roadmap

See the milestones for a rough roadmap

[weather.com]: weather.com
[weatherapi]: https://www.weatherapi.com/
[dknoodle/WUnderground.Net]: https://github.com/dknoodle/WUnderground.Net
[openweathermap]: https://openweathermap.org/api
[Meadow F7]: https://developer.wildernesslabs.co/Meadow/Meadow_Basics/Hardware/
[Waveshare E-Ink Display]: https://www.waveshare.com/2.9inch-e-Paper-Module.htm
[wunderground]: https://www.wunderground.com/weather/api