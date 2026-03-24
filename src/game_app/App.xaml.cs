using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CSpeedRush.Views;

namespace CSpeedRush;

/// <summary>
/// Main application class for C# Speed Rush.
/// </summary>
public class App : Application
{
    /// <summary>
    /// Initializes the application.
    /// </summary>
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    /// Called when the application framework initialization is complete.
    /// </summary>
    public override void OnFrameworkInitializationCompleted()
    {
        // Use the proper Avalonia 11 desktop lifetime so our RaceWindow is shown
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new RaceWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
