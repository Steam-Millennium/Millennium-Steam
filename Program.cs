using MillenniumToolkit;

var theme = ThemeManifest.CreateDefault("Fluenty");
var blocked = PrivacyGuard.BlockedTelemetryHosts();
Console.WriteLine($"Theme={theme.Name} LiveCss={theme.LiveCssEnabled} BlockedHosts={blocked.Length} Plugins={PluginCatalog.CoreCategories.Length}");
