using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using BOOSE.Drawing;
using BooseCanvas = BOOSE.BOOSEarchitecture.Canvas;

namespace BOOSEApp
{
    /// <summary>
    /// Shows a BOOSE <see cref="BooseCanvas"/> on screen. The BOOSE library only keeps a list
    /// of shapes (see <see cref="BooseCanvas.getBitmap"/>); this control draws that list with
    /// Avalonia every time the window is painted.
    /// </summary>
    public class CanvasView : Control
    {
        /// <summary>Thickness of the pen in pixels.</summary>
        public const double PenThickness = 3;

        /// <summary>Font size used by the write command.</summary>
        public const double FontSize = 16;

        private BooseCanvas _canvas = new BooseCanvas();

        /// <summary>
        /// Creates the view with an empty canvas of the default size.
        /// </summary>
        public CanvasView()
        {
            ClipToBounds = true;
            Width = _canvas.Width;
            Height = _canvas.Height;
        }

        /// <summary>
        /// The BOOSE canvas to show. Setting it resizes the view and redraws it.
        /// </summary>
        public BooseCanvas BooseCanvas
        {
            get => _canvas;
            set
            {
                _canvas = value ?? new BooseCanvas();
                Width = _canvas.Width;
                Height = _canvas.Height;
                InvalidateVisual();
            }
        }

        /// <summary>
        /// Draws the background and then every shape, in the order the program drew them.
        /// </summary>
        /// <param name="context">The Avalonia drawing context.</param>
        public override void Render(DrawingContext context)
        {
            var area = new Rect(0, 0, _canvas.Width, _canvas.Height);
            context.DrawRectangle(new SolidColorBrush(ToColor(_canvas.BackgroundColour)), null, area);

            using (context.PushClip(area))
            {
                foreach (Shape shape in _canvas.Shapes)
                {
                    DrawShape(context, shape);
                }
            }
        }

        /// <summary>
        /// Draws one shape.
        /// </summary>
        /// <param name="context">The Avalonia drawing context.</param>
        /// <param name="shape">The shape to draw.</param>
        private static void DrawShape(DrawingContext context, Shape shape)
        {
            var brush = new SolidColorBrush(ToColor(shape.Colour));
            var pen = new Pen(brush, PenThickness);

            switch (shape)
            {
                case LineShape line:
                    context.DrawLine(pen, new Point(line.X1, line.Y1), new Point(line.X2, line.Y2));
                    break;

                case CircleShape circle:
                    context.DrawEllipse(circle.Filled ? brush : null, pen,
                        new Point(circle.CentreX, circle.CentreY), circle.Radius, circle.Radius);
                    break;

                case RectShape rect:
                    context.DrawRectangle(rect.Filled ? brush : null, pen,
                        new Rect(rect.X, rect.Y, rect.Width, rect.Height));
                    break;

                case TriangleShape tri:
                    var geometry = new StreamGeometry();
                    using (StreamGeometryContext g = geometry.Open())
                    {
                        g.BeginFigure(new Point(tri.X + (tri.Width / 2.0), tri.Y), false);
                        g.LineTo(new Point(tri.X, tri.Y + tri.Height));
                        g.LineTo(new Point(tri.X + tri.Width, tri.Y + tri.Height));
                        g.EndFigure(true);
                    }

                    context.DrawGeometry(null, pen, geometry);
                    break;

                case TextShape text:
                    var formatted = new FormattedText(text.Text, CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight, Typeface.Default, FontSize, brush);
                    context.DrawText(formatted, new Point(text.X, text.Y));
                    break;
            }
        }

        /// <summary>
        /// Converts a BOOSE colour to an Avalonia colour.
        /// </summary>
        /// <param name="colour">The BOOSE colour (each part 0-255).</param>
        /// <returns>The Avalonia colour.</returns>
        private static Color ToColor(Colour colour)
        {
            return Color.FromRgb((byte)colour.Red, (byte)colour.Green, (byte)colour.Blue);
        }
    }
}
