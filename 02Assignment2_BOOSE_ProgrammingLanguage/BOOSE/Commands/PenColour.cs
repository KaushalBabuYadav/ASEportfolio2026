namespace BOOSE.Commands
{
    /// <summary>
    /// pen r,g,b (or pencolour r,g,b) – sets the colour for the drawing commands that follow.
    /// The example programs use "pen" and the specification uses "pencolour", so the
    /// <see cref="BOOSEarchitecture.CommandFactory"/> makes this command for both names.
    /// </summary>
    public class PenColour : CommandThreeParameters
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public PenColour()
        {
        }

        /// <summary>
        /// Works out red, green and blue, then sets the canvas pen colour.
        /// A value outside 0-255 is a run-time error (a CanvasException from the canvas).
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            Canvas.SetColour(param1, param2, param3);
        }
    }
}
