# H Suite · TrafficWatch

[راهنمای فارسی نصب، کنترل، پخش روی گوشی و به‌روزرسانی](HSuite/README.md) · [Windows installer builds](https://github.com/hamerstandr/TrafficWatch/actions/workflows/h-suite.yml)

Version 1.1 adds H.Drop, H.Gallery, H.Clipboard, H.Remote and H.Storage. See [pairing and signing](HSuite/README.md) for private HTTPS setup, transfer limits and the test certificate.

H.Center launches the four desktop applications plus H.Focus and H.Notes. The H Suite settings tab controls music and resumable downloads, shows attributed session bytes and switches the shared glass palette. Enable Local companion status only if you trust other processes on your Windows account.

Windows network usage monitor with a WPF desktop interface.

[راهنمای فارسی](README.fa.md) · [Changelog](CHANGELOG.md)

## Companion apps

| Application | Local status |
| --- | --- |
| [Music Player H](https://github.com/hamerstandr/music-player-H) | Playback position (%) |
| [DownloadManagerH](https://github.com/hamerstandr/DownloadManagerH) | Total download list size |
| [ToDoHWork2](https://github.com/hamerstandr/ToDoHWork2) | Open notebook count |

Build the latest sources and run the apps as the same Windows user. In **Settings → Dashboard Server**, check **Local companion status**. Look below the switch or hover over the monitor. Samples refresh every five seconds and expire after 16 seconds. Uncheck to stop sharing. Windows CI checks the libraries. End-to-end testing with a physical adapter and phone is pending.

Sharing defaults to off. The switch stores a DWORD in `HKCU\Software\TrafficWatch\CompanionStatus`. The current-user pipe `TrafficWatchPluginPipe` accepts a newline-delimited JSON request such as `{"method":"status","parameters":{"id":"music-player","value":42}}`. Only the app ID and number are reported. This does not authenticate individual processes within the same account. Do not rely on these values for access control. The separate DownloadManagerH plugin channel is now `DownloadManagerHPluginPipe`. Update external clients accordingly.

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

After launch, open the dashboard from the desktop app. The web listener now binds only to 127.0.0.1. Previous LAN URLs no longer work.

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
