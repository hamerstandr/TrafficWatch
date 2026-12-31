# H Suite · TrafficWatch

## Current integrated suite (December 31, 2026)

H Suite main now distinguishes disconnected, local network only, Iranian intranet only and Internet (HTTPS reachability is approximate). This update and the unified dashboard are in the **integrated** code, not the historical standalone prerelease. [Source and verification status](https://github.com/hamerstandr/H-Suite/blob/c3bc78c12994cac5cf9748f0b9b67c75283a4a06/docs/PRODUCT-STATUS.fa.md). 36 local tests and 132 visual renders passed; only Internet was measured physically. See [central releases](https://github.com/hamerstandr/H-Suite/releases); independent tags/packages have not been relabeled.


[راهنمای فارسی](README.fa.md) · [Windows source CI](https://github.com/hamerstandr/TrafficWatch/actions/workflows/h-suite.yml) · [H Suite](https://github.com/hamerstandr/H-Suite)

> **Integrated maintenance and releases:** Current integrated development is in [H Suite main](https://github.com/hamerstandr/H-Suite/tree/main/apps/TrafficWatch). Check [central Releases](https://github.com/hamerstandr/H-Suite/releases) for the current suite version. The independent [v2.1.0-preview.1](https://github.com/hamerstandr/TrafficWatch/releases/tag/v2.1.0-preview.1) and [developer reference package 2.1.0-preview.1](https://github.com/hamerstandr/TrafficWatch/pkgs/nuget/hamerstandr.TrafficWatch.Dashboard.Source) retain their existing content and version; they are not production Windows installers.

## Current source preview (2.1.0-preview.1)

TrafficWatch is the independent Windows network-monitor repository. The actively integrated H Suite source is [H-Suite](https://github.com/hamerstandr/H-Suite/tree/8ff821819cc0bbc90e7bc5b36561758c4c0be21b/apps/TrafficWatch). This branch ports its tested glass dashboard, Persian RTL cards and aligned numeric values, traffic graph palette, history and process-monitor views, and shared window icon, plus aligned log4net 3.7.0 project references and an isolated WPF visual QA harness. The standalone current-user companion pipe and local settings remain independent; do not assume interchangeability with newer H Suite builds.

- [Source prereleases](https://github.com/hamerstandr/TrafficWatch/releases): source only, not a signed Windows installer. Historical tracked generated output is excluded from release archives. Do not treat Actions artifacts as production installers.
- [Developer source package](https://github.com/hamerstandr/TrafficWatch/pkgs/nuget/hamerstandr.TrafficWatch.Dashboard.Source): a source reference for the dashboard add-on metadata contract, not an app or executable library. Availability depends on a successful package publish; see [package notes](DeveloperPackage/README.md).
- [VisualQA](VisualQA/README.md): 12 synthetic renders were successful in the H Suite source at 420×360 and 640×480. Standalone CI builds and runs them without packet capture. Actual capture, live companion connections, native taskbar interaction and installation are not claimed tested by this port.

The historical H Suite integration guide is [archived here](HSuite/README.md); current integrated installation is maintained separately. Enable Local companion status only on a trusted Windows account.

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

## Screenshots — actual WPF visual QA

These are unedited 640×480 PNG renders of the real TrafficWatch WPF views from the [successful Windows CI run](https://github.com/hamerstandr/TrafficWatch/actions/runs/52459894833) at source commit [`f17661d`](https://github.com/hamerstandr/TrafficWatch/commit/f17661db656832e89cb6c47ac07a7afc36b24096). The [isolated visual harness](VisualQA/README.md) uses synthetic values only; no packet capture, personal network usage, live process list, or installed app session is shown.

| Dashboard | Process-monitor graph |
| --- | --- |
| ![TrafficWatch dashboard, Persian RTL interface](docs/screenshots/dashboard-640.png) | ![TrafficWatch monitor graph, isolated test data](docs/screenshots/monitor-640.png) |

![TrafficWatch system monitor, isolated test data](docs/screenshots/system-640.png)

## What it does

- Displays live upload and download speeds, process-level network activity, and historical usage totals.
- Provides a system tray menu and a built-in web dashboard for viewing statistics in a browser.
- Includes separate Windows virtual-desktop helper projects and documentation for optional dashboard integrations.

## Build and run

The current [desktop project](TrafficWatch/TrafficWatch.csproj) and [WPF virtual-desktop project](VirtualDesktop.WPF/VirtualDesktop.WPF.csproj) target `net10.0-windows`. Use Windows and the .NET 10 SDK for a source build. Install a supported capture driver from its official source only if packet capture is needed.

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
