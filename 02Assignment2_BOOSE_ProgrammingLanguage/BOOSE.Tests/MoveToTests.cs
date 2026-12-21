using BOOSE.Commands;
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="MoveTo"/> command.
    /// </summary>
    [TestClass]
    public sealed class MoveToTests
    {
        /// <summary>
        /// moveto stores the new pen position in the canvas Xpos and Ypos and draws nothing.
        /// </summary>
        [TestMethod]
        public void MoveTo_SetsPenPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 100,150");

            Assert.AreEqual(100, canvas.Xpos);
            Assert.AreEqual(150, canvas.Ypos);
            Assert.IsEmpty(canvas.Shapes);
        }

        /// <summary>
        /// Two movetos in a row leave the pen at the second position.
        /// </summary>
        [TestMethod]
        public void MoveTo_Twice_PenIsAtSecondPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 100,150\nmoveto 20,30");

            Assert.AreEqual(20, canvas.Xpos);
            Assert.AreEqual(30, canvas.Ypos);
        }

        /// <summary>
        /// The factory makes a MoveTo object for "moveto", whatever the case.
        /// </summary>
        [TestMethod]
        public void Factory_MakesMoveTo_IgnoringCase()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<MoveTo>(factory.MakeCommand("MoveTo"));
        }

        /// <summary>
        /// moveto with one parameter is a syntax error that names the command and the line.
        /// </summary>
        [TestMethod]
        public void MoveTo_WrongNumberOfParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("moveto 100"));

            Assert.Contains("Line 1", e.Message);
            Assert.Contains("moveto", e.Message);
            Assert.Contains("should have 2", e.Message);
        }

        /// <summary>
        /// moveto with a parameter that is not a whole number is a syntax error.
        /// </summary>
        [TestMethod]
        public void MoveTo_ParameterNotANumber_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("moveto 100,abc"));

            Assert.Contains("abc", e.Message);
        }
    }
}
