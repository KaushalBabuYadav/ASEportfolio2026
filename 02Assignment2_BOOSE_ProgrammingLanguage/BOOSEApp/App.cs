using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace BOOSEApp
{
    /// <summary>
    /// The Avalonia application: sets the visual theme and creates the main window.
    /// </summary>
    public class App : Application
    {
        /// <summary>
        /// Loads the Fluent theme in light mode.
        /// </summary>
        public override void Initialize()
        {
            Styles.Add(new FluentTheme());
            RequestedThemeVariant = ThemeVariant.Light;
        }

        /// <summary>
        /// Creates the <see cref="MainWindow"/> once Avalonia has started.
        /// </summary>
        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
