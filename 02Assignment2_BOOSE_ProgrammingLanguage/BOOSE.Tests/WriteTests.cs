using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Write"/> command.
    /// </summary>
    [TestClass]
    public sealed class WriteTests
    {
        /// <summary>
        /// write with quoted text writes the text, without the quotes and keeping commas, at the pen position.
        /// </summary>
        [TestMethod]
        public void Write_QuotedText_WritesTextAtPenPosition()
        {
            Canvas canvas = TestHelper.Run("moveto 20,30\npen 0,255,0\nwrite \"Hello, BOOSE\"");

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(new TextShape(20, 30, "Hello, BOOSE", new Colour(0, 255, 0)), canvas.Shapes[0]);
        }

        /// <summary>
        /// write with a number writes the number.
        /// </summary>
        [TestMethod]
        public void Write_Number_WritesTheNumber()
        {
            Canvas canvas = TestHelper.Run("write 42");

            Assert.IsInstanceOfType<TextShape>(canvas.Shapes[0]);
            Assert.AreEqual("42", ((TextShape)canvas.Shapes[0]).Text);
        }

        /// <summary>
        /// write with nothing after it is a syntax error.
        /// </summary>
        [TestMethod]
        public void Write_Nothing_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("write"));

            Assert.Contains("write", e.Message);
        }

        /// <summary>
        /// write works out expressions: arithmetic, reals with a decimal point, and text joined with +.
        /// </summary>
        [TestMethod]
        public void Write_Expressions_WritesTheResult()
        {
            Canvas canvas = TestHelper.Run("write 2 + 3 * 4\nwrite 15.5 * 10.0\nwrite \"£\" + 99.99");

            Assert.HasCount(3, canvas.Shapes);
            Assert.AreEqual("14", ((TextShape)canvas.Shapes[0]).Text);
            Assert.AreEqual("155.0", ((TextShape)canvas.Shapes[1]).Text);
            Assert.AreEqual("£99.99", ((TextShape)canvas.Shapes[2]).Text);
        }

        /// <summary>
        /// write with a name that is not a declared variable is a syntax error.
        /// </summary>
        [TestMethod]
        public void Write_UndeclaredVariable_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("write total"));

            Assert.Contains("total", e.Message);
            Assert.Contains("not been declared", e.Message);
        }

        /// <summary>
        /// write 10 / 0 compiles but is a run-time error.
        /// </summary>
        [TestMethod]
        public void Write_DivisionByZero_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("write 10 / 0"));

            Assert.Contains("line 1", e.Message);
        }
    }
}
