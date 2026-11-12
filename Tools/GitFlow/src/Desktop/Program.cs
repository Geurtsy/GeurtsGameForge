// IMPORTANT: This script must comply with GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
using Avalonia;

namespace GeurtsGameForge.GitFlow.Desktop;

/// <summary>Starts the native desktop independently of Unity, a browser, or any running queue service.</summary>
internal static class Program
{
    /// <summary>Runs Avalonia using its native desktop lifetime and the current user's local settings.</summary>
    [STAThread]
    public static int Main(string[] arguments) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(arguments);

    /// <summary>Configures native rendering without introducing a Unity or WebView dependency.</summary>
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UsePlatformDetect();
}
