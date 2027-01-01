using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="SvgRenderer"/>, the visitor that turns a canvas into an SVG image for the web version.
    /// </summary>
    [TestClass]
    public sealed class SvgRendererTests
    {
        /// <summary>
        /// An empty canvas gives an SVG of the canvas size with a grey background and nothing else.
        /// </summary>
        [TestMethod]
        public void Render_EmptyCanvas_GivesSizeAndBackground()
        {
            string svg = SvgRenderer.Render(new Canvas());

            Assert.StartsWith("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"640\" height=\"480\" viewBox=\"0 0 640 480\">", svg);
            Assert.Contains("<rect x=\"0\" y=\"0\" width=\"640\" height=\"480\" fill=\"rgb(128,128,128)\"/>", svg);
            Assert.EndsWith("</svg>", svg);
        }

        /// <summary>
        /// Each kind of shape becomes the matching SVG element, in the order it was drawn, with its pen colour.
        /// (BOOSE has no triangle command, so the triangle is drawn on the canvas directly.)
        /// </summary>
        [TestMethod]
        public void Render_EachShape_GivesMatchingElement()
        {
            Canvas canvas = TestHelper.Run(
                "pen 255,0,0\nmoveto 10,20\ndrawto 30,40\n" +
                "circle 5\nrect 6,7\nwrite \"hello\"");
            canvas.Tri(8, 4);

            string svg = SvgRenderer.Render(canvas);

            Assert.Contains("<line x1=\"10\" y1=\"20\" x2=\"30\" y2=\"40\" stroke=\"rgb(255,0,0)\" stroke-width=\"3\"/>", svg);
            Assert.Contains("<circle cx=\"30\" cy=\"40\" r=\"5\" fill=\"none\" stroke=\"rgb(255,0,0)\" stroke-width=\"3\"/>", svg);
            Assert.Contains("<rect x=\"30\" y=\"40\" width=\"6\" height=\"7\" fill=\"none\" stroke=\"rgb(255,0,0)\" stroke-width=\"3\"/>", svg);
            Assert.Contains("<polygon points=\"34,40 30,44 38,44\" fill=\"none\" stroke=\"rgb(255,0,0)\" stroke-width=\"3\"/>", svg);
            Assert.Contains(">hello</text>", svg);
            Assert.IsLessThan(svg.IndexOf("<circle", StringComparison.Ordinal), svg.IndexOf("<line", StringComparison.Ordinal));
        }

        /// <summary>
        /// A filled circle or rectangle is filled with the pen colour.
        /// </summary>
        [TestMethod]
        public void Render_FilledShapes_AreFilled()
        {
            var canvas = new Canvas();
            canvas.SetColour(0, 0, 255);
            canvas.Circle(10, true);
            canvas.Rect(4, 4, true);

            string svg = SvgRenderer.Render(canvas);

            Assert.Contains("<circle cx=\"0\" cy=\"0\" r=\"10\" fill=\"rgb(0,0,255)\"", svg);
            Assert.Contains("<rect x=\"0\" y=\"0\" width=\"4\" height=\"4\" fill=\"rgb(0,0,255)\"", svg);
        }

        /// <summary>
        /// Text is escaped, so characters like &lt; and &amp; cannot break the SVG.
        /// </summary>
        [TestMethod]
        public void Render_Text_IsEscaped()
        {
            var canvas = new Canvas();
            canvas.WriteText("a < b & c");

            string svg = SvgRenderer.Render(canvas);

            Assert.Contains(">a &lt; b &amp; c</text>", svg);
            Assert.DoesNotContain("a < b", svg);
        }

        /// <summary>
        /// Colours are written as rgb(r,g,b).
        /// </summary>
        [TestMethod]
        public void ToSvg_WritesRgb()
        {
            Assert.AreEqual("rgb(1,22,255)", SvgRenderer.ToSvg(new Colour(1, 22, 255)));
        }

        /// <summary>
        /// Visitor pattern: each shape calls the visitor method for its own type.
        /// </summary>
        [TestMethod]
        public void Accept_CallsMatchingVisitMethod()
        {
            var visitor = new RecordingVisitor();
            Shape[] shapes =
            {
                new LineShape(0, 0, 1, 1, Colour.Black),
                new CircleShape(0, 0, 1, false, Colour.Black),
                new RectShape(0, 0, 1, 1, false, Colour.Black),
                new TriangleShape(0, 0, 1, 1, Colour.Black),
                new TextShape(0, 0, "t", Colour.Black),
            };

            foreach (Shape shape in shapes)
            {
                shape.Accept(visitor);
            }

            Assert.AreEqual("line,circle,rect,triangle,text", string.Join(",", visitor.Visited));
        }

        /// <summary>
        /// A visitor that records which Visit methods were called.
        /// </summary>
        private sealed class RecordingVisitor : IShapeVisitor
        {
            /// <summary>The names of the Visit methods called, in order.</summary>
            public List<string> Visited { get; } = new List<string>();

            /// <inheritdoc/>
            public void Visit(LineShape line) => Visited.Add("line");

            /// <inheritdoc/>
            public void Visit(CircleShape circle) => Visited.Add("circle");

            /// <inheritdoc/>
            public void Visit(RectShape rect) => Visited.Add("rect");

            /// <inheritdoc/>
            public void Visit(TriangleShape triangle) => Visited.Add("triangle");

            /// <inheritdoc/>
            public void Visit(TextShape text) => Visited.Add("text");
        }
    }
}
