# TrafficWatch

Windows network usage monitor with a WPF desktop interface.

[راهنمای فارسی](README.fa.md) · [Changelog](CHANGELOG.md)

## What it does

- Displays live upload and download speeds, process-level network activity, and historical usage totals.
- Provides a system tray menu and a built-in web dashboard for viewing statistics in a browser.
- Includes separate Windows virtual-desktop helper projects and documentation for optional dashboard integrations.

## Build and run

The current [desktop project](TrafficWatch/TrafficWatch.csproj) and [WPF virtual-desktop project](VirtualDesktop.WPF/VirtualDesktop.WPF.csproj) target `net10.0-windows`. Use Windows and the .NET 10 SDK for a source build; the Persian guide contains older build prerequisites.

```powershell
dotnet build .\TrafficWatch\TrafficWatch.csproj -c Release
dotnet run --project .\TrafficWatch\TrafficWatch.csproj
```

Open [TrafficWatch.sln](TrafficWatch.sln) in Visual Studio to inspect the full solution. Packet capture uses SharpPcap and PacketDotNet. A compatible capture driver, an active adapter and access to that adapter are necessary for capture. If speeds stay at zero, check the selected adapter and driver permissions before changing application settings.

After launch, open the dashboard from the desktop app. Keep dashboard access on your own machine unless you deliberately configure and secure network access; usage statistics may be sensitive.

## Repository map

| Path | Role |
|---|---|
| [TrafficWatch/](TrafficWatch/) | Main desktop app, capture services and dashboard assets |
| [HttpServer/](HttpServer/) | HTTP server library |
| [ServerTrafice/](ServerTrafice/) | Separate service project |
| [VirtualDesktop/](VirtualDesktop/) and [VirtualDesktop.WPF/](VirtualDesktop.WPF/) | Virtual desktop helpers |
| [Dashboard add-on development guide](DASHBOARD_ADDON_DEVELOPMENT_GUIDE.md) | Dashboard extensions |
| [Download Manager integration](TRAFFICWATCH_DOWNLOADMENGER_INTEGRATION.md) | Optional integration |

Third-party libraries are subject to their own licenses. For a bug report, include the Windows version, capture driver and steps to reproduce, but omit personal traffic data and packet captures.

## Checking startup behavior

Startup is configured per Windows user. [Program.cs](TrafficWatch/Program.cs) handles the `StartUp` preference under `HKCU\SOFTWARE\TrafficWatch` and the sign-in entry under `HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run`. If the setting appears to be ignored, check Startup Apps under the same Windows account and compare the executable path with the build you launched.
