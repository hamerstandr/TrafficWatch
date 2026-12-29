# TrafficWatch dashboard add-on source reference

**2.1.0-preview.1 · developer source reference, not a runtime library or installer**

Use this package to inspect the actual dashboard add-on metadata model and sample serialized fields. The source copy in `contentFiles/any/any/TrafficWatch.Dashboard/AddonInfo.cs` is marked `buildAction=None`; installing this NuGet package does not compile or run code, start a service, install a driver or request access. JSON metadata fields include ID, name, description, version, author, enabled state, order, icon path, settings and optional API endpoint/port. `IsInstalled` is runtime-only. The sample does not register any real integration and omits endpoint/token, file and user data.

For developers who explicitly choose to adapt this source: the original model uses Newtonsoft.Json. The API endpoint must be trusted, local and validated by the host; do not expose this service publicly. No API credentials, network traffic, user data or executable payloads are included. The standalone plugin contracts differ from the latest integrated [H Suite](https://github.com/hamerstandr/H-Suite). Its shared Core and UI libraries are maintained separately.

Registry source: `https://nuget.pkg.github.com/hamerstandr/index.json`. Set up GitHub Packages authentication according to official GitHub documentation. To obtain the model, restore package ID `hamerstandr.TrafficWatch.Dashboard.Source` with exact version `2.1.0-preview.1` and inspect its contents in the local NuGet cache. Do not assume a registry entry exists until publication succeeds.

No new license or redistribution rights are granted. Repository: https://github.com/hamerstandr/TrafficWatch. Respect all source and third-party rights.
