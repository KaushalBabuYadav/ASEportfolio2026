using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Rect"/> command.
    /// </summary>
    [TestClass]
    public sealed class RectTests
    {
        /// <summary>
        /// rect draws an outline rectangle with its top-left corner at the pen position.
        /// </summary>
        [TestMethod]
        public void Rect_DrawsOutlineRectangleFromPenPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 150,50\nrect 150,100");

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new RectShape(150, 50, 150, 100, false, Colour.Black), canvas.Shapes[0]);
        }

        /// <summary>
        /// rect with one parameter is a syntax error.
        /// </summary>
        [TestMethod]
        public void Rect_WrongNumberOfParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("rect 150"));

            Assert.Contains("rect", e.Message);
            Assert.Contains("should have 2", e.Message);
        }

        /// <summary>
        /// A negative width is a run-time error.
        /// </summary>
        [TestMethod]
        public void Rect_NegativeWidth_IsRuntimeError()
        {
            Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("rect -5,10"));
        }
    }
}
