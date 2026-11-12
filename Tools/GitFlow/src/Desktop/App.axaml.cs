// IMPORTANT: This script must comply with GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsTechnicalTechnique.md and folder placement rules in GeurtsGameForgeCommandments/GeurtsTechniques/GeurtsFolderStructureTechnique.md.
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace GeurtsGameForge.GitFlow.Desktop;

/// <summary>Owns desktop services and their cleanup; damaged settings open in preservation mode.</summary>
public partial class App : Application
{
    private StateStore? _store;
    public static string DefaultDataDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GeurtsGameForge", "GitFlow");

    /// <summary>Loads the local application resources without contacting external services.</summary>
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    /// <summary>Creates the independent window or performs a hidden native startup check for release validation.</summary>
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime lifetime)
        {
            var arguments = lifetime.Args ?? [];
            var dataDirectory = Argument(arguments, "--data-directory") ?? DefaultDataDirectory;
            DiagnosticLog? diagnostics = null;
            string? failure = null;
            var state = new ApplicationState();
            try
            {
                _store = new StateStore(dataDirectory);
                diagnostics = new DiagnosticLog(dataDirectory);
                state = _store.Load();
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                failure = DiagnosticLog.Redact(exception.Message);
            }
            var model = new MainViewModel(_store, diagnostics, state, failure);
            var window = new MainWindow { DataContext = model, Width = state.Preferences.WindowWidth, Height = state.Preferences.WindowHeight };
            model.ApplyAppearance();
            var startupReport = Argument(arguments, "--startup-check");
            if (startupReport is not null)
            {
                // Construct the real native window and XAML, but never show it or take desktop focus.
                lifetime.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                Dispatcher.UIThread.Post(async () =>
                {
                    var code = 0;
                    try
                    {
                        await model.InitializeAsync();
                        await File.WriteAllTextAsync(startupReport, JsonSerializer.Serialize(new
                        {
                            version = "0.1.0", nativeWindowCreated = window.PlatformImpl is not null,
                            unityAssemblyLoaded = AppDomain.CurrentDomain.GetAssemblies().Any(assembly => assembly.GetName().Name?.StartsWith("Unity", StringComparison.Ordinal) == true),
                            git = model.GitVersion, startupError = model.ErrorMessage,
                            repositoryCount = model.Repositories.Count
                        }));
                        if (!string.IsNullOrEmpty(model.ErrorMessage)) code = 1;
                    }
                    catch (Exception exception)
                    {
                        await File.WriteAllTextAsync(startupReport, DiagnosticLog.Redact(exception.ToString()));
                        code = 1;
                    }
                    finally { window.DataContext = null; window.Close(); lifetime.Shutdown(code); }
                });
            }
            else
            {
                lifetime.MainWindow = window;
                window.Opened += async (_, _) => await model.InitializeAsync();
            }
            lifetime.Exit += (_, _) => { model.Dispose(); _store?.Dispose(); };
        }
        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>Reads a supported paired command-line option without interpreting arbitrary commands.</summary>
    private static string? Argument(string[] arguments, string name)
    {
        var position = Array.IndexOf(arguments, name);
        return position >= 0 && position + 1 < arguments.Length ? arguments[position + 1] : null;
    }
}
