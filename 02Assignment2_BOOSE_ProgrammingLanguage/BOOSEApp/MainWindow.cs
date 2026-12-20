using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using BOOSE;

namespace BOOSEApp
{
    /// <summary>
    /// The main window: a text box for the BOOSE program, a grey drawing area,
    /// a Run button and a box for error messages.
    /// </summary>
    public class MainWindow : Window
    {
        /// <summary>Width of the drawing area in pixels.</summary>
        public const int CanvasWidth = 640;

        /// <summary>Height of the drawing area in pixels.</summary>
        public const int CanvasHeight = 480;

        private readonly TextBox _programBox;
        private readonly Border _canvasArea;
        private readonly Button _runButton;
        private readonly TextBox _messagesBox;

        /// <summary>
        /// Builds the window and its controls.
        /// </summary>
        public MainWindow()
        {
            Title = "BOOSE - Kaushal Babu Yadav";
            Width = 1150;
            Height = 720;

            _programBox = new TextBox
            {
                AcceptsReturn = true,
                AcceptsTab = true,
                TextWrapping = TextWrapping.NoWrap,
                FontFamily = new FontFamily("Menlo"),
                Text = "moveto 100,100\npen 0,255,0\ncircle 50"
            };

            _canvasArea = new Border
            {
                Background = Brushes.LightGray,
                Width = CanvasWidth,
                Height = CanvasHeight,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            };

            _runButton = new Button
            {
                Content = "Run",
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 8, 10, 0)
            };
            _runButton.Click += OnRunClicked;

            _messagesBox = new TextBox
            {
                IsReadOnly = true,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Height = 120,
                Margin = new Thickness(0, 8, 0, 0)
            };

            var grid = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("*,Auto"),
                RowDefinitions = new RowDefinitions("*,Auto,Auto"),
                Margin = new Thickness(10)
            };

            _programBox.Margin = new Thickness(0, 0, 10, 0);
            Grid.SetRow(_programBox, 0);
            Grid.SetColumn(_programBox, 0);

            Grid.SetRow(_canvasArea, 0);
            Grid.SetColumn(_canvasArea, 1);

            Grid.SetRow(_runButton, 1);
            Grid.SetColumn(_runButton, 0);

            Grid.SetRow(_messagesBox, 2);
            Grid.SetColumn(_messagesBox, 0);
            Grid.SetColumnSpan(_messagesBox, 2);

            grid.Children.Add(_programBox);
            grid.Children.Add(_canvasArea);
            grid.Children.Add(_runButton);
            grid.Children.Add(_messagesBox);

            Content = grid;
        }

        /// <summary>
        /// Called when Run is clicked. For now it only shows the BOOSE version;
        /// the BOOSE parser and runtime are connected in Feature 1.
        /// </summary>
        /// <param name="sender">The Run button.</param>
        /// <param name="e">Event details (not used).</param>
        private void OnRunClicked(object? sender, RoutedEventArgs e)
        {
            _messagesBox.Text = AboutBOOSE.About() + "\nThe BOOSE engine is not connected yet (it is added in Feature 1).";
        }
    }
}
