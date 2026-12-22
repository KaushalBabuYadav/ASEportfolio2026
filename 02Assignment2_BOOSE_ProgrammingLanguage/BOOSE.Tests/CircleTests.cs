using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Circle"/> command.
    /// </summary>
    [TestClass]
    public sealed class CircleTests
    {
        /// <summary>
        /// circle draws an outline circle centred on the pen position and does not move the pen.
        /// </summary>
        [TestMethod]
        public void Circle_DrawsOutlineCircleAtPenPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 100,150\ncircle 50");

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new CircleShape(100, 150, 50, false, Colour.Black), canvas.Shapes[0]);
            Assert.AreEqual(100, canvas.Xpos);
            Assert.AreEqual(150, canvas.Ypos);
        }

        /// <summary>
        /// circle with two parameters is a syntax error.
        /// </summary>
        [TestMethod]
        public void Circle_WrongNumberOfParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 10,20"));

            Assert.Contains("circle", e.Message);
            Assert.Contains("should have 1", e.Message);
        }

        /// <summary>
        /// circle 0 passes the syntax check but is a run-time error that gives the line number.
        /// </summary>
        [TestMethod]
        public void Circle_ZeroRadius_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(
                () => TestHelper.Run("moveto 10,10\ncircle 0"));

            Assert.Contains("line 2", e.Message);
            Assert.Contains("radius", e.Message);
        }

        /// <summary>
        /// The radius can be an expression; a real is cut down to its whole part.
        /// </summary>
        [TestMethod]
        public void Circle_ExpressionRadius_IsWorkedOut()
        {
            Canvas canvas = TestHelper.Run("circle 10 * 5\ncircle 7.9");

            Assert.AreEqual(50, ((CircleShape)canvas.Shapes[0]).Radius);
            Assert.AreEqual(7, ((CircleShape)canvas.Shapes[1]).Radius);
        }
    }
}
