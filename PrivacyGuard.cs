namespace MillenniumToolkit;

public static class PrivacyGuard
{
    public static string[] BlockedTelemetryHosts() =>
        new[] { "crash.steampowered.com", "metrics.steampowered.com" };
}
