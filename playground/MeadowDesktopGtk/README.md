# Meadow Linux Desktop: GTK Display

Demonstrates how to simulate an onboard  graphics display using Meadow Linux.

## Used Tech

* Meadow Linux
* [GTK Display]
* [Configuration]
* [Logging]
* Inversion of control
  * [microsoft/MinIoC]

[Configuration]: https://developer.wildernesslabs.co/Meadow/Meadow.OS/Configuration
[GTK Display]: https://developer.wildernesslabs.co/docs/api/Meadow.Foundation/Meadow.Foundation.Displays.GtkDisplay.html
[Logging]: https://github.com/WildernessLabs/Meadow.Logging/blob/main/readme.md
[microsoft/MinIoC]: https://github.com/microsoft/MinIoC

## How to run

```pwsh
# Setup missing dependencies once
git submodule init
git submodule update
```

```pwsh
dotnet run --project ./MeadowDesktopGtk --configuration Release
```

![](./screenshots/gtk-display.jpg)