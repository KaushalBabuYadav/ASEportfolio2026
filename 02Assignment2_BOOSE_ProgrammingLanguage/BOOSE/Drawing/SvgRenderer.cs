using System.Globalization;
using System.Net;
using System.Text;
using BOOSE.BOOSEarchitecture;

namespace BOOSE.Drawing
{
    /// <summary>
    /// Turns the shapes on a <see cref="Canvas"/> into an SVG image (text that a web browser can
    /// show). It is a visitor (<see cref="IShapeVisitor"/>): each Visit method writes one SVG element.
    /// The sizes match the desktop app: a 3 pixel pen, 16 pixel text, and a grey background.
    /// </summary>
    public sealed class SvgRenderer : IShapeVisitor
    {
        /// <summary>Pen thickness in pixels, the same as the desktop app.</summary>
        public const int PenThickness = 3;

        /// <summary>Text size in pixels, the same as the desktop app.</summary>
        public const int FontSize = 16;

        private readonly StringBuilder svg = new StringBuilder();

        /// <summary>
        /// Makes a complete SVG image of a canvas: its size, its background colour and every shape
        /// in the order they were drawn.
        /// </summary>
        /// <param name="canvas">The canvas after a program has run.</param>
        /// <returns>The SVG image as text.</returns>
        public static string Render(Canvas canvas)
        {
            var renderer = new SvgRenderer();
            renderer.svg.Append(CultureInfo.InvariantCulture,
                $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{canvas.Width}\" height=\"{canvas.Height}\" viewBox=\"0 0 {canvas.Width} {canvas.Height}\">");
            renderer.svg.Append(CultureInfo.InvariantCulture,
                $"<rect x=\"0\" y=\"0\" width=\"{canvas.Width}\" height=\"{canvas.Height}\" fill=\"{ToSvg(canvas.BackgroundColour)}\"/>");
            foreach (Shape shape in canvas.Shapes)
            {
                shape.Accept(renderer);
            }

            renderer.svg.Append("</svg>");
            return renderer.svg.ToString();
        }

        /// <summary>Writes an SVG line.</summary>
        /// <param name="line">The line.</param>
        public void Visit(LineShape line)
        {
            svg.Append(CultureInfo.InvariantCulture,
                $"<line x1=\"{line.X1}\" y1=\"{line.Y1}\" x2=\"{line.X2}\" y2=\"{line.Y2}\" {Stroke(line.Colour)}/>");
        }

        /// <summary>Writes an SVG circle (filled or outline).</summary>
        /// <param name="circle">The circle.</param>
        public void Visit(CircleShape circle)
        {
            svg.Append(CultureInfo.InvariantCulture,
                $"<circle cx=\"{circle.CentreX}\" cy=\"{circle.CentreY}\" r=\"{circle.Radius}\" {Fill(circle.Filled, circle.Colour)} {Stroke(circle.Colour)}/>");
        }

        /// <summary>Writes an SVG rectangle (filled or outline).</summary>
        /// <param name="rect">The rectangle.</param>
        public void Visit(RectShape rect)
        {
            svg.Append(CultureInfo.InvariantCulture,
                $"<rect x=\"{rect.X}\" y=\"{rect.Y}\" width=\"{rect.Width}\" height=\"{rect.Height}\" {Fill(rect.Filled, rect.Colour)} {Stroke(rect.Colour)}/>");
        }

        /// <summary>Writes an SVG triangle: top-middle, bottom-left and bottom-right of its box.</summary>
        /// <param name="triangle">The triangle.</param>
        public void Visit(TriangleShape triangle)
        {
            double topX = triangle.X + (triangle.Width / 2.0);
            int bottom = triangle.Y + triangle.Height;
            int right = triangle.X + triangle.Width;
            svg.Append(CultureInfo.InvariantCulture,
                $"<polygon points=\"{topX},{triangle.Y} {triangle.X},{bottom} {right},{bottom}\" fill=\"none\" {Stroke(triangle.Colour)}/>");
        }

        /// <summary>
        /// Writes SVG text with its top-left corner at the pen position (like the desktop app).
        /// Characters such as &lt; and &amp; are escaped so the text cannot break the SVG.
        /// </summary>
        /// <param name="text">The text.</param>
        public void Visit(TextShape text)
        {
            svg.Append(CultureInfo.InvariantCulture,
                $"<text x=\"{text.X}\" y=\"{text.Y}\" font-family=\"sans-serif\" font-size=\"{FontSize}\" dominant-baseline=\"hanging\" fill=\"{ToSvg(text.Colour)}\">{WebUtility.HtmlEncode(text.Text)}</text>");
        }

        /// <summary>
        /// Converts a colour to SVG form, e.g. rgb(255,0,0).
        /// </summary>
        /// <param name="colour">The colour.</param>
        /// <returns>The colour as SVG text.</returns>
        public static string ToSvg(Colour colour)
        {
            return string.Create(CultureInfo.InvariantCulture, $"rgb({colour.Red},{colour.Green},{colour.Blue})");
        }

        private static string Stroke(Colour colour) => $"stroke=\"{ToSvg(colour)}\" stroke-width=\"{PenThickness}\"";

        private static string Fill(bool filled, Colour colour) => filled ? $"fill=\"{ToSvg(colour)}\"" : "fill=\"none\"";
    }
}
