namespace BOOSE.Drawing
{
    /// <summary>
    /// Base type for everything drawn on a <see cref="BOOSEarchitecture.Canvas"/>.
    /// The canvas keeps a list of shapes; a front end (desktop, web or text) draws them
    /// in its own way, so the BOOSE library does not depend on any graphics library.
    /// </summary>
    /// <param name="Colour">Pen colour used for the shape.</param>
    public abstract record Shape(Colour Colour)
    {
        /// <summary>
        /// Visitor pattern: calls the visitor's Visit method for this kind of shape, so code that
        /// draws or exports shapes (see <see cref="IShapeVisitor"/>) does not need a type switch.
        /// </summary>
        /// <param name="visitor">The visitor, e.g. an <see cref="SvgRenderer"/>.</param>
        public abstract void Accept(IShapeVisitor visitor);
    }

    /// <summary>
    /// A straight line from (X1,Y1) to (X2,Y2), made by drawto.
    /// </summary>
    /// <param name="X1">Start x.</param>
    /// <param name="Y1">Start y.</param>
    /// <param name="X2">End x.</param>
    /// <param name="Y2">End y.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record LineShape(int X1, int Y1, int X2, int Y2, Colour Colour) : Shape(Colour)
    {
        /// <summary>Calls <see cref="IShapeVisitor.Visit(LineShape)"/> for this shape.</summary>
        /// <param name="visitor">The visitor.</param>
        public override void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }

    /// <summary>
    /// A circle centred on (CentreX,CentreY), made by circle.
    /// </summary>
    /// <param name="CentreX">Centre x (the pen position).</param>
    /// <param name="CentreY">Centre y (the pen position).</param>
    /// <param name="Radius">Radius in pixels.</param>
    /// <param name="Filled">True for a solid circle, false for an outline.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record CircleShape(int CentreX, int CentreY, int Radius, bool Filled, Colour Colour) : Shape(Colour)
    {
        /// <summary>Calls <see cref="IShapeVisitor.Visit(CircleShape)"/> for this shape.</summary>
        /// <param name="visitor">The visitor.</param>
        public override void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }

    /// <summary>
    /// A rectangle whose top-left corner is (X,Y), made by rect.
    /// </summary>
    /// <param name="X">Left (the pen x position).</param>
    /// <param name="Y">Top (the pen y position).</param>
    /// <param name="Width">Width in pixels.</param>
    /// <param name="Height">Height in pixels.</param>
    /// <param name="Filled">True for a solid rectangle, false for an outline.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record RectShape(int X, int Y, int Width, int Height, bool Filled, Colour Colour) : Shape(Colour)
    {
        /// <summary>Calls <see cref="IShapeVisitor.Visit(RectShape)"/> for this shape.</summary>
        /// <param name="visitor">The visitor.</param>
        public override void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }

    /// <summary>
    /// A triangle inside the bounding rectangle whose top-left corner is (X,Y):
    /// its points are top-middle, bottom-left and bottom-right.
    /// </summary>
    /// <param name="X">Left of the bounding rectangle.</param>
    /// <param name="Y">Top of the bounding rectangle.</param>
    /// <param name="Width">Width of the bounding rectangle.</param>
    /// <param name="Height">Height of the bounding rectangle.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record TriangleShape(int X, int Y, int Width, int Height, Colour Colour) : Shape(Colour)
    {
        /// <summary>Calls <see cref="IShapeVisitor.Visit(TriangleShape)"/> for this shape.</summary>
        /// <param name="visitor">The visitor.</param>
        public override void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }

    /// <summary>
    /// Text written at (X,Y), made by write.
    /// </summary>
    /// <param name="X">Left of the text (the pen x position).</param>
    /// <param name="Y">Top of the text (the pen y position).</param>
    /// <param name="Text">The text to show.</param>
    /// <param name="Colour">Pen colour.</param>
    public sealed record TextShape(int X, int Y, string Text, Colour Colour) : Shape(Colour)
    {
        /// <summary>Calls <see cref="IShapeVisitor.Visit(TextShape)"/> for this shape.</summary>
        /// <param name="visitor">The visitor.</param>
        public override void Accept(IShapeVisitor visitor) => visitor.Visit(this);
    }
}
