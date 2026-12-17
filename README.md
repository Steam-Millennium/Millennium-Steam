# Millennium-Steam

Open-source modding framework (`v3.7.0`, by **SteamClientHomebrew**) for applying custom skins, live CSS stylesheets, and community plugins to the desktop **Steam Client** CEF interface with zero telemetry or crash-report tracking.

<p align="center">
<img width="2050" height="1308" alt="images1" src="https://github.com/user-attachments/assets/55c056b0-75de-4995-acd7-b4ef07f1546a" />
<img width="1802" height="1080" alt="images2" src="https://github.com/user-attachments/assets/ce8cf36b-93e3-4d0f-89eb-6a0608914d79" />


## Live CSS Editor and CEF Theme Customization
- **Dynamic skin profiles**: validates theme `skin.json` bundles and live stylesheet hot-reload hooks cleanly in [`ThemeManifest.cs`](files/ThemeManifest.cs).
- **SteamBrew plugin index**: resolves curated community add-ons from `PluginDatabase` via [`PluginCatalog.cs`](files/PluginCatalog.cs).

<p align="center">
<img width="1802" height="1080" alt="images3" src="https://github.com/user-attachments/assets/c87d85c9-5aa5-4125-a1ce-0eb37f8a35d0" />
<img width="1802" height="1080" alt="images4" src="https://github.com/user-attachments/assets/194f9fe9-4fa2-42e8-a823-e000cea62ca1" />


## Privacy Safeguards and Portable Layout
1. Disables built-in analytics endpoints and crash telemetry out of the box via [`PrivacyGuard.cs`](files/PrivacyGuard.cs).
2. Review the `.NET 8` project target in [`MillenniumToolkit.csproj`](files/MillenniumToolkit.csproj) (`dotnet build`).
<img width="1802" height="1080" alt="images5" src="https://github.com/user-attachments/assets/afda005a-789f-44ad-bbbf-5375e3d8dfa1" />
