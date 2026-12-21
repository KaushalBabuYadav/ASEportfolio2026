namespace BOOSE.Commands
{
    /// <summary>
    /// rect w,h – draws an outline rectangle of width w and height h with its
    /// top-left corner at the pen position.
    /// </summary>
    public class Rect : CommandTwoParameters
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Rect()
        {
        }

        /// <summary>
        /// Works out the width and height, then draws the rectangle on the canvas.
        /// A width or height of 0 or less is a run-time error.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            Canvas.Rect(param1, param2, false);
        }
    }
}
