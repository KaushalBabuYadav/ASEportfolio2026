using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="Canvas"/>: size, pen position, pen colour and its error checks.
    /// </summary>
    [TestClass]
    public sealed class CanvasTests
    {
        /// <summary>
        /// A new canvas is 640 x 480, with the pen at 0,0, a black pen and nothing drawn.
        /// </summary>
        [TestMethod]
        public void NewCanvas_HasDefaultSizePenAndColour()
        {
            var canvas = new Canvas();

            Assert.AreEqual(640, canvas.Width);
            Assert.AreEqual(480, canvas.Height);
            Assert.AreEqual(0, canvas.Xpos);
            Assert.AreEqual(0, canvas.Ypos);
            Assert.AreEqual(Colour.Black, canvas.PenColour);
            Assert.IsEmpty(canvas.Shapes);
        }

        /// <summary>
        /// A colour value outside 0-255 throws a CanvasException and leaves the pen colour unchanged.
        /// </summary>
        [TestMethod]
        public void SetColour_OutOfRange_ThrowsCanvasException()
        {
            var canvas = new Canvas();

            Assert.ThrowsExactly<CanvasException>(() => canvas.SetColour(256, 0, 0));
            Assert.ThrowsExactly<CanvasException>(() => canvas.SetColour(0, -1, 0));
            Assert.AreEqual(Colour.Black, canvas.PenColour);
        }

        /// <summary>
        /// A canvas size of 0 or less throws a CanvasException.
        /// </summary>
        [TestMethod]
        public void Set_InvalidSize_ThrowsCanvasException()
        {
            var canvas = new Canvas();

            Assert.ThrowsExactly<CanvasException>(() => canvas.Set(0, 100));
        }

        /// <summary>
        /// Reset puts the pen back at 0,0 in black; Clear removes everything drawn.
        /// </summary>
        [TestMethod]
        public void ResetAndClear_RestorePenAndRemoveShapes()
        {
            var canvas = new Canvas();
            canvas.SetColour(255, 0, 0);
            canvas.MoveTo(10, 20);
            canvas.DrawTo(30, 40);

            canvas.Reset();
            canvas.Clear();

            Assert.AreEqual(0, canvas.Xpos);
            Assert.AreEqual(0, canvas.Ypos);
            Assert.AreEqual(Colour.Black, canvas.PenColour);
            Assert.IsEmpty(canvas.Shapes);
        }

        /// <summary>
        /// A circle with a radius of 0 throws a CanvasException.
        /// </summary>
        [TestMethod]
        public void Circle_ZeroRadius_ThrowsCanvasException()
        {
            var canvas = new Canvas();

            Assert.ThrowsExactly<CanvasException>(() => canvas.Circle(0, false));
        }
    }
}
