using BOOSE.Drawing;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// The BOOSE drawing surface. It implements <see cref="ICanvas"/> by keeping the pen
    /// position, the pen colour and a list of <see cref="Shape"/> objects ("display list").
    /// <see cref="getBitmap"/> returns that list, and the front end draws it.
    /// Keeping drawing separate from the screen means the library works on any platform
    /// and the drawing can be checked in unit tests.
    /// </summary>
    public class Canvas : ICanvas
    {
        /// <summary>Default width of the drawing area in pixels.</summary>
        public const int DefaultWidth = 640;

        /// <summary>Default height of the drawing area in pixels.</summary>
        public const int DefaultHeight = 480;

        private readonly List<Shape> shapes = new List<Shape>();

        /// <summary>
        /// Creates a canvas of the default size (640 x 480) with the pen at 0,0 and the colour black.
        /// </summary>
        public Canvas()
        {
            Set(DefaultWidth, DefaultHeight);
            Reset();
        }

        /// <summary>Width of the drawing area in pixels.</summary>
        public int Width { get; private set; }

        /// <summary>Height of the drawing area in pixels.</summary>
        public int Height { get; private set; }

        /// <summary>Background colour (mid grey by default).</summary>
        public Colour BackgroundColour { get; set; } = Colour.Grey;

        /// <summary>The current pen colour.</summary>
        public Colour PenColour { get; private set; } = Colour.Black;

        /// <summary>X position of next drawing operation.</summary>
        public int Xpos { get; set; }

        /// <summary>Y position of next drawing operation.</summary>
        public int Ypos { get; set; }

        /// <summary>Everything drawn so far, in the order it was drawn.</summary>
        public IReadOnlyList<Shape> Shapes => shapes;

        /// <summary>
        /// Sets the size of the drawing area and clears it.
        /// </summary>
        /// <param name="width">Width in pixels (must be more than 0).</param>
        /// <param name="height">Height in pixels (must be more than 0).</param>
        /// <exception cref="CanvasException">Thrown if width or height is 0 or less.</exception>
        public void Set(int width, int height)
        {
            if (width <= 0 || height <= 0)
            {
                throw new CanvasException($"Invalid canvas size {width},{height}: width and height must be more than 0");
            }

            Width = width;
            Height = height;
            Clear();
        }

        /// <summary>
        /// Sets the pen colour.
        /// </summary>
        /// <param name="red">Red part (0-255).</param>
        /// <param name="green">Green part (0-255).</param>
        /// <param name="blue">Blue part (0-255).</param>
        /// <exception cref="CanvasException">Thrown if any part is outside 0-255.</exception>
        public void SetColour(int red, int green, int blue)
        {
            if (!Colour.IsValid(red, green, blue))
            {
                throw new CanvasException($"Invalid colour {red},{green},{blue}: each value must be from 0 to 255");
            }

            PenColour = new Colour(red, green, blue);
        }

        /// <summary>
        /// Moves the pen to x,y without drawing.
        /// </summary>
        /// <param name="x">New x position.</param>
        /// <param name="y">New y position.</param>
        public void MoveTo(int x, int y)
        {
            Xpos = x;
            Ypos = y;
        }

        /// <summary>
        /// Draws a line from the pen position to x,y and moves the pen to x,y.
        /// </summary>
        /// <param name="x">End x position.</param>
        /// <param name="y">End y position.</param>
        public void DrawTo(int x, int y)
        {
            shapes.Add(new LineShape(Xpos, Ypos, x, y, PenColour));
            Xpos = x;
            Ypos = y;
        }

        /// <summary>
        /// Removes everything drawn, leaving the background colour.
        /// </summary>
        public void Clear()
        {
            shapes.Clear();
        }

        /// <summary>
        /// Moves the pen to 0,0 and sets the pen colour back to black.
        /// </summary>
        public void Reset()
        {
            Xpos = 0;
            Ypos = 0;
            PenColour = Colour.Black;
        }

        /// <summary>
        /// Draws a circle centred on the pen position.
        /// </summary>
        /// <param name="radius">Radius in pixels (must be more than 0).</param>
        /// <param name="filled">True for a solid circle, false for an outline.</param>
        /// <exception cref="CanvasException">Thrown if the radius is 0 or less.</exception>
        public void Circle(int radius, bool filled)
        {
            if (radius <= 0)
            {
                throw new CanvasException($"Invalid circle radius {radius}: it must be more than 0");
            }

            shapes.Add(new CircleShape(Xpos, Ypos, radius, filled, PenColour));
        }

        /// <summary>
        /// Draws a rectangle with its top-left corner at the pen position.
        /// </summary>
        /// <param name="width">Width in pixels (must be more than 0).</param>
        /// <param name="height">Height in pixels (must be more than 0).</param>
        /// <param name="filled">True for a solid rectangle, false for an outline.</param>
        /// <exception cref="CanvasException">Thrown if the width or height is 0 or less.</exception>
        public void Rect(int width, int height, bool filled)
        {
            if (width <= 0 || height <= 0)
            {
                throw new CanvasException($"Invalid rectangle size {width},{height}: width and height must be more than 0");
            }

            shapes.Add(new RectShape(Xpos, Ypos, width, height, filled, PenColour));
        }

        /// <summary>
        /// Draws a triangle inside a bounding rectangle whose top-left corner is the pen position.
        /// </summary>
        /// <param name="width">Width of the bounding rectangle (must be more than 0).</param>
        /// <param name="height">Height of the bounding rectangle (must be more than 0).</param>
        /// <exception cref="CanvasException">Thrown if the width or height is 0 or less.</exception>
        public void Tri(int width, int height)
        {
            if (width <= 0 || height <= 0)
            {
                throw new CanvasException($"Invalid triangle size {width},{height}: width and height must be more than 0");
            }

            shapes.Add(new TriangleShape(Xpos, Ypos, width, height, PenColour));
        }

        /// <summary>
        /// Writes text with its top-left corner at the pen position.
        /// </summary>
        /// <param name="text">The text to write.</param>
        public void WriteText(string text)
        {
            shapes.Add(new TextShape(Xpos, Ypos, text ?? string.Empty, PenColour));
        }

        /// <summary>
        /// Returns the list of shapes drawn so far (an <see cref="IReadOnlyList{Shape}"/>),
        /// for the front end to display.
        /// </summary>
        /// <returns>The display list.</returns>
        public object getBitmap()
        {
            return shapes;
        }
    }
}
