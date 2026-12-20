using Avalonia;

namespace BOOSEApp
{
    /// <summary>
    /// Starts the BOOSE desktop application.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Program entry point: builds the Avalonia application and opens the main window.
        /// </summary>
        /// <param name="args">Command-line arguments (not used).</param>
        [STAThread]
        public static void Main(string[] args)
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        /// <summary>
        /// Configures Avalonia to use this <see cref="App"/> on the current platform (macOS, Windows or Linux).
        /// </summary>
        /// <returns>The configured application builder.</returns>
        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .LogToTrace();
        }
    }
}
