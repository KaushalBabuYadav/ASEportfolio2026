using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="PenColour"/> command (pen / pencolour).
    /// </summary>
    [TestClass]
    public sealed class PenColourTests
    {
        /// <summary>
        /// pen sets the colour used by the shapes drawn after it.
        /// </summary>
        [TestMethod]
        public void Pen_SetsColourOfFollowingShapes()
        {
            Canvas canvas = TestHelper.Run("pen 255,0,0\ncircle 10");

            Assert.AreEqual(new Colour(255, 0, 0), canvas.PenColour);
            Assert.AreEqual(new Colour(255, 0, 0), canvas.Shapes[0].Colour);
        }

        /// <summary>
        /// pencolour (the name in the specification) does the same as pen.
        /// </summary>
        [TestMethod]
        public void PenColour_IsTheSameAsPen()
        {
            Canvas canvas = TestHelper.Run("pencolour 0,0,255");

            Assert.AreEqual(new Colour(0, 0, 255), canvas.PenColour);
        }

        /// <summary>
        /// pen with two parameters is a syntax error that says it needs 3, using the name typed.
        /// </summary>
        [TestMethod]
        public void Pen_WrongNumberOfParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("pen 255,0"));

            Assert.Contains("pen,", e.Message);
            Assert.Contains("should have 3", e.Message);
        }

        /// <summary>
        /// A colour value over 255 is a run-time error (not a syntax error), as in Dr Mullier's version.
        /// </summary>
        [TestMethod]
        public void Pen_ValueOver255_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("pen 256,0,0"));

            Assert.Contains("line 1", e.Message);
            Assert.Contains("colour", e.Message);
        }
    }
}
