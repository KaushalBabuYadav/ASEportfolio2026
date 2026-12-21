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
    }
}
