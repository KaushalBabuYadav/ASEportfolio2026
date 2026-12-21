namespace BOOSE.Commands
{
    /// <summary>
    /// circle r – draws an outline circle of radius r centred on the pen position.
    /// </summary>
    public class Circle : CommandOneParameter
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Circle()
        {
        }

        /// <summary>
        /// Works out the radius, then draws the circle on the canvas.
        /// A radius of 0 or less is a run-time error (a CanvasException from the canvas).
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            Canvas.Circle(param1, false);
        }
    }
}
