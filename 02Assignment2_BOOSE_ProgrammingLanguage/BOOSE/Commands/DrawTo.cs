namespace BOOSE.Commands
{
    /// <summary>
    /// drawto x,y – draws a line in the pen colour from the pen position to x,y,
    /// then leaves the pen at x,y.
    /// </summary>
    public class DrawTo : CommandTwoParameters
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public DrawTo()
        {
        }

        /// <summary>
        /// Works out x and y, then draws the line on the canvas.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            Canvas.DrawTo(param1, param2);
        }
    }
}
