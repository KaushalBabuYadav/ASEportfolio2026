namespace BOOSE.Commands
{
    /// <summary>
    /// moveto x,y – moves the pen to x,y without drawing.
    /// </summary>
    public class MoveTo : CommandTwoParameters
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public MoveTo()
        {
        }

        /// <summary>
        /// Works out x and y, then moves the canvas pen there.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            Canvas.MoveTo(param1, param2);
        }
    }
}
