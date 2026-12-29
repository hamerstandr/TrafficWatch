# TrafficWatch visual QA

This standalone WPF render harness creates a plain `Application` rather than the TrafficWatch startup application. It never starts packet capture, the web server, companion publisher, or add-on refresh timers. Download and system-monitor constructor preview modes use static synthetic values; the process monitor is fed a synthetic NAT sample (`-1`) and does not enumerate processes.

Run from the repository root with .NET 10 SDK:

```powershell
dotnet run --project apps/TrafficWatch/VisualQA/TrafficVisualQA.csproj -c Release -- C:\Temp\TrafficVisualQA
```

The harness measures, arranges, and saves PNGs for compact and expanded sizes. The production dashboard remains RTL, numeric transfer rates read left-to-right, with no change to capture, settings, server, or service contracts. Floating network widgets intentionally remain tray-oriented (no new taskbar presence); full windows carry the shared H Suite traffic icon. This is a layout and resource test, not a physical shell-button or live network validation.
