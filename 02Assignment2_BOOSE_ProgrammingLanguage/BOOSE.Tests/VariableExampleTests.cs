using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSE.Tests
{
    /// <summary>
    /// Runs Dr Mullier's 2Variables example programs (copied exactly) and checks what they draw.
    /// </summary>
    [TestClass]
    public sealed class VariableExampleTests
    {
        /// <summary>The example program 2Variables/1restrictedInts.boose.</summary>
        private const string RestrictedInts =
            "*use of variables that won't violate restrictions\r\n" +
            "int radius = 50\r\n" +
            "int width\r\n" +
            "width = 2*radius\r\n" +
            "int height = 100\r\n" +
            "int colour = 255\r\n" +
            "pen colour,0,0\r\n" +
            "moveto 100, 100\r\n" +
            "circle radius\r\n" +
            "pen 0,colour,0\r\n" +
            "rect width, height\r\n";

        /// <summary>The example program 2Variables/1unrestrictedInts.boose.</summary>
        private const string UnrestrictedInts =
            "*use of variables that will violate restrictions, need to run replace int class to get this to run\r\n" +
            "int radius = 50\r\n" +
            "int width\r\n" +
            "int number\r\n" +
            "width = 2*radius\r\n" +
            "int height = 100\r\n" +
            "int red = 255\r\n" +
            "int green = 128\r\n" +
            "pen red,0,0\r\n" +
            "moveto 100, 100\r\n" +
            "circle radius\r\n" +
            "rect width, height\r\n" +
            "pen red,0,0\r\n" +
            "moveto 150, 150\r\n" +
            "circle radius\r\n" +
            "\r\n";

        /// <summary>The example program 2Variables/2restrictedReals.boose.</summary>
        private const string RestrictedReals =
            "*demonstrate use of real values with no restriction violations\r\n" +
            "pen 0,0,255\r\n" +
            "real length = 15.5\r\n" +
            "real width = 10.0\r\n" +
            "write length * width";

        /// <summary>The example program 2Variables/2unrestrictedReals.boose.</summary>
        private const string UnrestrictedReals =
            "*demonstrate use of real values which violates restrictions. You will need to replace the Real class to get this working\r\n" +
            "pen 0,0,255\r\n" +
            "real length = 15.5\r\n" +
            "real width = 10.0\r\n" +
            "real pi = 3.14159\r\n" +
            "real radius = 27.7\r\n" +
            "real circ = 2 * pi * radius\r\n" +
            "real another\r\n" +
            "real more\r\n" +
            "moveto 100,100\r\n" +
            "write length * width\r\n" +
            "moveto 100,125\r\n" +
            "write circ";


        /// <summary>The example program 2Variables/3restrictedArrays.boose.</summary>
        private const string RestrictedArrays =
            "int x = 0\r\n" +
            "real y\r\n" +
            "array int nums 10\r\n" +
            "poke nums 5 = 99\r\n" +
            "peek x = nums 5\r\n" +
            "circle x\r\n" +
            "array real prices 10\r\n" +
            "poke prices 5 = 99.99\r\n" +
            "peek y = prices 5\r\n" +
            "write \"£\"+y";

        /// <summary>The example program 2Variables/3unrestrictedArrays.boose.</summary>
        private const string UnrestrictedArrays =
            "*unrestricted array example, you will need to replace the Array class to get this to run.\r\n" +
            "int x\r\n" +
            "real y\r\n" +
            "array int nums 10\r\n" +
            "array real prices 10\r\n" +
            "array real logs 10\r\n" +
            "poke nums 5 = 99\r\n" +
            "peek x = nums 5\r\n" +
            "circle x\r\n" +
            "poke prices 5 = 99.99\r\n" +
            "peek y = prices 5\r\n" +
            "write \"£\"+y";

        /// <summary>
        /// 1restrictedInts draws a red circle of radius 50 and a green 100 x 100 rectangle at 100,100.
        /// </summary>
        [TestMethod]
        public void RestrictedInts_DrawsRedCircleAndGreenRectangle()
        {
            Canvas canvas = TestHelper.Run(RestrictedInts);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 100, 50, false, new Colour(255, 0, 0)), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(100, 100, 100, 100, false, new Colour(0, 255, 0)), canvas.Shapes[1]);
        }

        /// <summary>
        /// 1unrestrictedInts draws two red circles and a red rectangle.
        /// </summary>
        [TestMethod]
        public void UnrestrictedInts_DrawsTwoCirclesAndARectangle()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedInts);
            var red = new Colour(255, 0, 0);

            Assert.HasCount(3, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 100, 50, false, red), canvas.Shapes[0]);
            Assert.AreEqual(new RectShape(100, 100, 100, 100, false, red), canvas.Shapes[1]);
            Assert.AreEqual(new CircleShape(150, 150, 50, false, red), canvas.Shapes[2]);
        }

        /// <summary>
        /// 2restrictedReals writes 155.0 in blue.
        /// </summary>
        [TestMethod]
        public void RestrictedReals_Writes155Point0()
        {
            Canvas canvas = TestHelper.Run(RestrictedReals);

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new TextShape(0, 0, "155.0", new Colour(0, 0, 255)), canvas.Shapes[0]);
        }

        /// <summary>
        /// 2unrestrictedReals writes 155.0 and 174.044086, matching Dr Mullier's screenshot.
        /// </summary>
        [TestMethod]
        public void UnrestrictedReals_WritesLikeTheScreenshot()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedReals);
            var blue = new Colour(0, 0, 255);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new TextShape(100, 100, "155.0", blue), canvas.Shapes[0]);
            Assert.AreEqual(new TextShape(100, 125, "174.044086", blue), canvas.Shapes[1]);
        }
        /// <summary>
        /// 3restrictedArrays draws a circle of radius 99 (peeked from nums) and writes £99.99 (peeked from prices).
        /// </summary>
        [TestMethod]
        public void RestrictedArrays_DrawsCircle99AndWritesPrice()
        {
            Canvas canvas = TestHelper.Run(RestrictedArrays);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 99, false, Colour.Black), canvas.Shapes[0]);
            Assert.AreEqual(new TextShape(0, 0, "£99.99", Colour.Black), canvas.Shapes[1]);
        }

        /// <summary>
        /// 3unrestrictedArrays (three arrays) draws the same circle and writes the same price.
        /// </summary>
        [TestMethod]
        public void UnrestrictedArrays_DrawsCircle99AndWritesPrice()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedArrays);

            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new CircleShape(0, 0, 99, false, Colour.Black), canvas.Shapes[0]);
            Assert.AreEqual(new TextShape(0, 0, "£99.99", Colour.Black), canvas.Shapes[1]);
        }
    }
}
