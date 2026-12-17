namespace MillenniumToolkit;

public sealed record ThemeManifest(string Name, string AccentHex, bool LiveCssEnabled, bool Portable)
{
    public static ThemeManifest CreateDefault(string name) =>
        new(name, "#3B82F6", LiveCssEnabled: true, Portable: true);
}
