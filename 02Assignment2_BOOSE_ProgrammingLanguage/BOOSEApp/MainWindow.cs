using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using BOOSE;
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BooseCanvas = BOOSE.BOOSEarchitecture.Canvas;

namespace BOOSEApp
{
    /// <summary>
    /// The main window: a text box for the BOOSE program, the drawing area,
    /// Run / Load / Clear buttons and a box for messages and errors.
    /// </summary>
    public class MainWindow : Window
    {
        /// <summary>The program shown when the app starts (Dr Mullier's first BasicDrawing example).</summary>
        public const string StartProgram =
            "*demonstrate BOOSE working with no commands that violate restrictions\n" +
            "moveto 100,100\n" +
            "pen 0,255,0\n" +
            "circle 50\n" +
            "pen 255,0,0\n" +
            "moveto 150,50\n" +
            "rect 50,100\n";

        private readonly TextBox _programBox;
        private readonly CanvasView _canvasView;
        private readonly TextBox _messagesBox;

        /// <summary>
        /// Builds the window and its controls.
        /// </summary>
        public MainWindow()
        {
            Title = "BOOSE - Kaushal Babu Yadav";
            Width = 1200;
            Height = 760;

            _programBox = new TextBox
            {
                AcceptsReturn = true,
                AcceptsTab = true,
                TextWrapping = TextWrapping.NoWrap,
                FontFamily = new FontFamily("Menlo"),
                Text = StartProgram,
                Margin = new Thickness(0, 0, 10, 0)
            };

            _canvasView = new CanvasView();
            var canvasBorder = new Border
            {
                Child = _canvasView,
                BorderBrush = Brushes.DimGray,
                BorderThickness = new Thickness(1),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            };

            var runButton = new Button { Content = "Run", Width = 100, HorizontalContentAlignment = HorizontalAlignment.Center };
            runButton.Click += OnRunClicked;
            var loadButton = new Button { Content = "Load...", Width = 100, HorizontalContentAlignment = HorizontalAlignment.Center };
            loadButton.Click += OnLoadClicked;
            var clearButton = new Button { Content = "Clear", Width = 100, HorizontalContentAlignment = HorizontalAlignment.Center };
            clearButton.Click += OnClearClicked;

            var buttons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                Margin = new Thickness(0, 8, 0, 0)
            };
            buttons.Children.Add(runButton);
            buttons.Children.Add(loadButton);
            buttons.Children.Add(clearButton);

            _messagesBox = new TextBox
            {
                IsReadOnly = true,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Height = 140,
                Margin = new Thickness(0, 8, 0, 0),
                Text = AboutBOOSE.About()
            };

            var grid = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("*,Auto"),
                RowDefinitions = new RowDefinitions("*,Auto,Auto"),
                Margin = new Thickness(10)
            };

            Grid.SetRow(_programBox, 0);
            Grid.SetColumn(_programBox, 0);
            Grid.SetRow(canvasBorder, 0);
            Grid.SetColumn(canvasBorder, 1);
            Grid.SetRow(buttons, 1);
            Grid.SetColumn(buttons, 0);
            Grid.SetRow(_messagesBox, 2);
            Grid.SetColumn(_messagesBox, 0);
            Grid.SetColumnSpan(_messagesBox, 2);

            grid.Children.Add(_programBox);
            grid.Children.Add(canvasBorder);
            grid.Children.Add(buttons);
            grid.Children.Add(_messagesBox);

            Content = grid;
        }

        /// <summary>
        /// Compiles and runs the program in the text box. Syntax errors (a
        /// <see cref="ParserException"/>) are all listed and nothing runs; otherwise the
        /// program runs and any run-time error (a <see cref="BOOSEException"/>) is shown,
        /// with whatever was drawn before it.
        /// </summary>
        /// <param name="sender">The Run button.</param>
        /// <param name="e">Event details (not used).</param>
        private void OnRunClicked(object? sender, RoutedEventArgs e)
        {
            var canvas = new BooseCanvas();
            var program = new StoredProgram(canvas);
            var parser = new Parser(new CommandFactory(), program);

            try
            {
                parser.ParseProgram(_programBox.Text ?? string.Empty);
            }
            catch (ParserException ex)
            {
                _canvasView.BooseCanvas = canvas;
                ShowMessage($"Syntax errors ({parser.Errors.Count}) - the program was not run:\n{ex.Message}", true);
                return;
            }

            try
            {
                program.Run();
                ShowMessage($"Program ran successfully: {program.Count} commands, {canvas.Shapes.Count} shapes drawn.", false);
            }
            catch (BOOSEException ex)
            {
                ShowMessage(ex.Message, true);
            }
            catch (Exception ex)
            {
                ShowMessage($"Unexpected error: {ex.Message}", true);
            }

            _canvasView.BooseCanvas = canvas;
        }

        /// <summary>
        /// Lets the user pick a .boose file and puts its text in the program box.
        /// </summary>
        /// <param name="sender">The Load button.</param>
        /// <param name="e">Event details (not used).</param>
        private async void OnLoadClicked(object? sender, RoutedEventArgs e)
        {
            try
            {
                var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
                {
                    Title = "Open a BOOSE program",
                    AllowMultiple = false,
                    FileTypeFilter = new[]
                    {
                        new FilePickerFileType("BOOSE programs") { Patterns = new[] { "*.boose", "*.txt" } }
                    }
                });

                if (files.Count == 0)
                {
                    return;
                }

                await using Stream stream = await files[0].OpenReadAsync();
                using var reader = new StreamReader(stream);
                _programBox.Text = await reader.ReadToEndAsync();
                ShowMessage($"Loaded {files[0].Name}. Click Run to run it.", false);
            }
            catch (Exception ex)
            {
                ShowMessage($"Could not load the file: {ex.Message}", true);
            }
        }

        /// <summary>
        /// Clears the drawing area and the messages (the program text is kept).
        /// </summary>
        /// <param name="sender">The Clear button.</param>
        /// <param name="e">Event details (not used).</param>
        private void OnClearClicked(object? sender, RoutedEventArgs e)
        {
            _canvasView.BooseCanvas = new BooseCanvas();
            ShowMessage(AboutBOOSE.About(), false);
        }

        /// <summary>
        /// Shows a message in the bottom box, in red for errors.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="isError">True for an error.</param>
        private void ShowMessage(string message, bool isError)
        {
            _messagesBox.Text = message;
            _messagesBox.Foreground = isError ? Brushes.DarkRed : Brushes.Black;
        }
    }
}
