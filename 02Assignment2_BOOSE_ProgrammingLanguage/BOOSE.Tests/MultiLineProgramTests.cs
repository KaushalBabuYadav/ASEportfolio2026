using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for whole multi-line programs, using Dr Mullier's BasicDrawing example programs.
    /// </summary>
    [TestClass]
    public sealed class MultiLineProgramTests
    {
        /// <summary>The example program 1BasicDrawing/1restrictedDrawing.boose.</summary>
        private const string RestrictedDrawing =
            "*demonstrate BOOSE working with no commands that violate restrictions\n" +
            "moveto 100,100\n" +
            "pen 0,255,0\n" +
            "circle 50\n" +
            "pen 255,0,0\n" +
            "moveto 150,50\n" +
            "rect 50,100\n";

        /// <summary>The example program 1BasicDrawing/1unrestrictedDrawing.boose.</summary>
        private const string UnrestrictedDrawing =
            "*to run this program you will need to replace several drawing methods and facilities.\n" +
            "moveto 100,150\n" +
            "pen 0,0,255\n" +
            "circle 150\n" +
            "pen 255,0,0\n" +
            "moveto 150,50\n" +
            "rect 150,100\n" +
            "moveto 150,200\n" +
            "pen 0,0,255\n" +
            "circle 150\n" +
            "pen 255,0,0\n" +
            "moveto 150,50\n" +
            "rect 150,100\n";

        /// <summary>
        /// The first example compiles to 6 commands and draws a green circle and a red rectangle,
        /// leaving the pen at 150,50 in red.
        /// </summary>
        [TestMethod]
        public void RestrictedDrawingExample_DrawsGreenCircleAndRedRectangle()
        {
            var canvas = new Canvas();
            var program = new StoredProgram(canvas);
            new Parser(new CommandFactory(), program).ParseProgram(RestrictedDrawing);

            program.Run();

            Assert.HasCount(6, program);
            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 100, 50, false, new Colour(0, 255, 0)), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(150, 50, 50, 100, false, new Colour(255, 0, 0)), canvas.Shapes[1]);
            Assert.AreEqual(150, canvas.Xpos);
            Assert.AreEqual(50, canvas.Ypos);
            Assert.AreEqual(new Colour(255, 0, 0), canvas.PenColour);
        }

        /// <summary>
        /// The second example draws two blue circles and two red rectangles, in program order.
        /// </summary>
        [TestMethod]
        public void UnrestrictedDrawingExample_DrawsTwoCirclesAndTwoRectangles()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedDrawing);

            Assert.HasCount(4, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 150, 150, false, new Colour(0, 0, 255)), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(150, 50, 150, 100, false, new Colour(255, 0, 0)), canvas.Shapes[1]);
            Assert.AreEqual(new CircleShape(150, 200, 150, false, new Colour(0, 0, 255)), canvas.Shapes[2]);
            Assert.AreEqual(new RectShape(150, 50, 150, 100, false, new Colour(255, 0, 0)), canvas.Shapes[3]);
        }

        /// <summary>
        /// A program with mistakes on several lines reports every syntax error with its line
        /// number, and nothing is run.
        /// </summary>
        [TestMethod]
        public void ProgramWithSeveralErrors_ReportsEveryLine()
        {
            var canvas = new Canvas();
            var program = new StoredProgram(canvas);
            var parser = new Parser(new CommandFactory(), program);

            ParserException e = Assert.ThrowsExactly<ParserException>(
                () => parser.ParseProgram("moveto 100,100\npen 255,0\nxmoveto 10,10\ncircle 50\nrect 10"));

            Assert.HasCount(3, parser.Errors);
            Assert.Contains("Line 2", e.Message);
            Assert.Contains("Line 3", e.Message);
            Assert.Contains("Line 5", e.Message);
            Assert.IsEmpty(canvas.Shapes);
        }
    }
}
