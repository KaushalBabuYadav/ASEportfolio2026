namespace BOOSE.Drawing
{
    /// <summary>
    /// Visitor pattern for the shapes on a canvas. Each front end that needs to turn shapes into
    /// something else (for example SVG for the web version) implements one Visit method per kind
    /// of shape, and calls <see cref="Shape.Accept"/> on each shape. Adding a new output format
    /// then means adding a new visitor, without changing the shape classes.
    /// </summary>
    public interface IShapeVisitor
    {
        /// <summary>Visits a line.</summary>
        /// <param name="line">The line.</param>
        void Visit(LineShape line);

        /// <summary>Visits a circle.</summary>
        /// <param name="circle">The circle.</param>
        void Visit(CircleShape circle);

        /// <summary>Visits a rectangle.</summary>
        /// <param name="rect">The rectangle.</param>
        void Visit(RectShape rect);

        /// <summary>Visits a triangle.</summary>
        /// <param name="triangle">The triangle.</param>
        void Visit(TriangleShape triangle);

        /// <summary>Visits some text.</summary>
        /// <param name="text">The text.</param>
        void Visit(TextShape text);
    }
}
