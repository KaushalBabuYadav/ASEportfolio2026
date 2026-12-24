using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSE.Tests
{
    /// <summary>
    /// Runs Dr Mullier's 3IfsAndLoops example programs (copied exactly) and checks what they draw.
    /// </summary>
    [TestClass]
    public sealed class IfsAndLoopsExampleTests
    {
        /// <summary>The example program 3IfsAndLoops/1restrictedIfs.boose.</summary>
        private const string RestrictedIfs =
            "*example of an if statement which won't violate restrictions\r\n" +
            "*change the value of width to see the circle change size\r\n" +
            "int control = 50\r\n" +
            "if control < 10\r\n" +
            "\tpen 255,0,0\r\n" +
            "\tcircle 20\r\n" +
            "else\r\n" +
            "\tpen 0,255,0\r\n" +
            "\tcircle 100\r\n" +
            "end if";

        /// <summary>The example program 3IfsAndLoops/1unrestrictedIfs.boose.</summary>
        private const string UnrestrictedIfs =
            "*example of an if statement which will violate restrictions, you will need to replace the If class.\r\n" +
            "*change the value of control to see the circle change size\r\n" +
            "int control = 50\r\n" +
            "if control < 10\r\n" +
            "\tif control < 5\r\n" +
            "\t\tpen 255,0,0\r\n" +
            "\telse\r\n" +
            "\t\tpen 0,0,255\r\n" +
            "\tend if\r\n" +
            "\tcircle 20\r\n" +
            "\trect 20,20\r\n" +
            "else\r\n" +
            "\tpen 0,255,0\r\n" +
            "\tcircle 100\r\n" +
            "\trect 100,100\r\n" +
            "end if";

        /// <summary>The example program 3IfsAndLoops/2restriclesWhiles.boose.</summary>
        private const string RestrictedWhiles =
            "*example of an if statement which won't violate restrictions\r\n" +
            "moveto 100,100\r\n" +
            "int width = 9\r\n" +
            "int height = 100\r\n" +
            "pen 255,128,0\r\n" +
            "while height > 50\r\n" +
            "\tcircle height\r\n" +
            "\theight = height - 15\r\n" +
            "end while\r\n" +
            "pen 0,255,0\r\n" +
            "moveto 25,25\r\n" +
            "rect 100,100";

        /// <summary>The example program 3IfsAndLoops/2unrestrictedWhiles.boose.</summary>
        private const string UnrestrictedWhiles =
            "*example of a while statement which will violate restrictions, you will need to replace the While class.\r\n" +
            "moveto 100,100\r\n" +
            "int width = 9\r\n" +
            "int height = 150\r\n" +
            "pen 255,128,128\r\n" +
            "while height > 50\r\n" +
            "\tcircle height\r\n" +
            "\theight = height - 15\r\n" +
            "\tif height < 100\r\n" +
            "\t\tpen 0,128,255\r\n" +
            "\tend if\r\n" +
            "end while\r\n" +
            "pen 0,255,0\r\n" +
            "moveto 50,50\r\n" +
            "height = 50\r\n" +
            "while height > 10\r\n" +
            "\trect height, height\r\n" +
            "\theight = height - 10\r\n" +
            "end while\r\n";

        /// <summary>The example program 3IfsAndLoops/3restrictedFors.boose.</summary>
        private const string RestrictedFors =
            "*example of an for statement which won't violate restrictions\r\n" +
            "pen 255,0,0\r\n" +
            "moveto 100,100\r\n" +
            "for count = 1 to 10 step 2\r\n" +
            "\tcircle count * 10\r\n" +
            "end for";

        /// <summary>The example program 3IfsAndLoops/3unrestrictedFors.boose.</summary>
        private const string UnrestrictedFors =
            "*example of a for statement which will violate restrictions, you will need to replace the For class.\r\n" +
            "pen 255,0,0\r\n" +
            "moveto 200,200\r\n" +
            "for count = 1 to 20 step 2\r\n" +
            "\tcircle count * 10\r\n" +
            "end for\r\n" +
            "pen 0,255,0\r\n" +
            "moveto 150,150\r\n" +
            "for count = 20 to 1 step -2\r\n" +
            "\tcircle count * 10\r\n" +
            "end for\r\n" +
            "pen 0,0,255\r\n" +
            "for count2 = 30 to 10 step -1\r\n" +
            "\tcircle count2 * 20\r\n" +
            "end for";

        private static readonly Colour Red = new Colour(255, 0, 0);
        private static readonly Colour Green = new Colour(0, 255, 0);
        private static readonly Colour Blue = new Colour(0, 0, 255);

        /// <summary>
        /// Lists the radius of every circle drawn with the given colour, e.g. "10,30,50".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <param name="colour">The colour to look for.</param>
        /// <returns>The radii, separated by commas.</returns>
        private static string Radii(Canvas canvas, Colour colour)
        {
            return string.Join(",", canvas.Shapes.OfType<CircleShape>().Where(c => c.Colour == colour).Select(c => c.Radius));
        }

        /// <summary>
        /// 1restrictedIfs: control is 50, so the else part draws a green circle of radius 100.
        /// </summary>
        [TestMethod]
        public void RestrictedIfs_RunsElsePart()
        {
            Canvas canvas = TestHelper.Run(RestrictedIfs);

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 100, false, Green), canvas.Shapes[0]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 50 draws a green circle and square of size 100,
        /// matching Dr Mullier's first screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control50_DrawsGreenCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 100, false, Green), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 100, 100, false, Green), canvas.Shapes[1]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 5 runs the else of the nested if: a blue circle and
        /// square of size 20, matching Dr Mullier's second screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control5_DrawsBlueCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs.Replace("int control = 50", "int control = 5"));

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 20, false, Blue), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 20, 20, false, Blue), canvas.Shapes[1]);
        }

        /// <summary>
        /// 1unrestrictedIfs with control = 3 runs the true part of the nested if: red.
        /// </summary>
        [TestMethod]
        public void UnrestrictedIfs_Control3_DrawsRedCircleAndSquare()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedIfs.Replace("int control = 50", "int control = 3"));

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 20, false, Red), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(0, 0, 20, 20, false, Red), canvas.Shapes[1]);
        }

        /// <summary>
        /// 2restriclesWhiles draws orange circles of radius 100, 85, 70 and 55, then a green square.
        /// </summary>
        [TestMethod]
        public void RestrictedWhiles_DrawsFourCirclesAndASquare()
        {
            Canvas canvas = TestHelper.Run(RestrictedWhiles);

            Assert.HasCount(5, canvas.Shapes);
            Assert.AreEqual("100,85,70,55", Radii(canvas, new Colour(255, 128, 0)));
            Assert.AreEqual(new CircleShape(100, 100, 100, false, new Colour(255, 128, 0)), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(25, 25, 100, 100, false, Green), canvas.Shapes[4]);
        }

        /// <summary>
        /// 2unrestrictedWhiles: four pink circles, then (after height drops below 100) three blue
        /// circles, then four green squares, matching Dr Mullier's screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedWhiles_MatchesScreenshot()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedWhiles);

            Assert.HasCount(11, canvas.Shapes);
            Assert.AreEqual("150,135,120,105", Radii(canvas, new Colour(255, 128, 128)));
            Assert.AreEqual("90,75,60", Radii(canvas, new Colour(0, 128, 255)));
            Assert.AreEqual(
                "50,40,30,20",
                string.Join(",", canvas.Shapes.OfType<RectShape>().Where(r => r.X == 50 && r.Y == 50 && r.Colour == Green).Select(r => r.Width)));
        }

        /// <summary>
        /// 3restrictedFors draws red circles of radius 10, 30, 50, 70 and 90 (count = 1, 3, 5, 7, 9).
        /// </summary>
        [TestMethod]
        public void RestrictedFors_DrawsFiveCircles()
        {
            Canvas canvas = TestHelper.Run(RestrictedFors);

            Assert.HasCount(5, canvas.Shapes);
            Assert.AreEqual("10,30,50,70,90", Radii(canvas, Red));
            Assert.AreEqual(new CircleShape(100, 100, 10, false, Red), canvas.Shapes[0]);
        }

        /// <summary>
        /// 3unrestrictedFors counts up, counts down with the same variable, and counts down with a
        /// second variable: 10 red, 10 green and 21 blue circles, matching Dr Mullier's screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedFors_MatchesScreenshot()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedFors);

            Assert.HasCount(41, canvas.Shapes);
            Assert.AreEqual("10,30,50,70,90,110,130,150,170,190", Radii(canvas, Red));
            Assert.AreEqual("200,180,160,140,120,100,80,60,40,20", Radii(canvas, Green));
            Assert.AreEqual(string.Join(",", Enumerable.Range(10, 21).Reverse().Select(c => c * 20)), Radii(canvas, Blue));
            Assert.AreEqual(new CircleShape(200, 200, 10, false, Red), canvas.Shapes[0]);
            Assert.AreEqual(new CircleShape(150, 150, 600, false, Blue), canvas.Shapes[20]);
        }
    }
}
