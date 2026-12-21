using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="DrawTo"/> command.
    /// </summary>
    [TestClass]
    public sealed class DrawToTests
    {
        /// <summary>
        /// drawto draws a line from the old pen position to x,y and moves the pen (Xpos, Ypos) to x,y.
        /// </summary>
        [TestMethod]
        public void DrawTo_DrawsLineAndMovesPen()
        {
            Canvas canvas = TestHelper.Run("moveto 10,20\ndrawto 100,150");

            Assert.AreEqual(100, canvas.Xpos);
            Assert.AreEqual(150, canvas.Ypos);
            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new LineShape(10, 20, 100, 150, Colour.Black), canvas.Shapes[0]);
        }

        /// <summary>
        /// Two drawtos join up: the second line starts where the first one ended.
        /// </summary>
        [TestMethod]
        public void DrawTo_Twice_SecondLineStartsAtEndOfFirst()
        {
            Canvas canvas = TestHelper.Run("drawto 50,0\ndrawto 50,50");

            Assert.AreEqual(50, canvas.Xpos);
            Assert.AreEqual(50, canvas.Ypos);
            Assert.HasCount(2, canvas.Shapes);
            Assert.AreEqual(new LineShape(0, 0, 50, 0, Colour.Black), canvas.Shapes[0]);
            Assert.AreEqual(new LineShape(50, 0, 50, 50, Colour.Black), canvas.Shapes[1]);
        }

        /// <summary>
        /// drawto with three parameters is a syntax error.
        /// </summary>
        [TestMethod]
        public void DrawTo_WrongNumberOfParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("drawto 1,2,3"));

            Assert.Contains("drawto", e.Message);
            Assert.Contains("should have 2", e.Message);
        }
    }
}
