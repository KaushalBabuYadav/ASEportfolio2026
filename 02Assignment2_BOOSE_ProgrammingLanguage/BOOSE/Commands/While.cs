namespace BOOSE.Commands
{
    /// <summary>
    /// while condition – runs the lines up to the matching "end while" again and again
    /// while the condition is true. The condition is tested before each pass, so if it is
    /// false at the start the lines do not run at all.
    /// </summary>
    public sealed class While : CompoundCommand
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public While()
        {
        }

        /// <summary>A while is closed by "end while".</summary>
        public override string BlockType => "while";

        /// <summary>
        /// Tests the condition. If it is false, jumps past the end while.
        /// </summary>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the condition does not give true or false.</exception>
        public override void Execute()
        {
            if (!TestCondition())
            {
                JumpPastEnd();
            }
        }

        /// <summary>
        /// At the end while, goes back to the while so its condition is tested again.
        /// </summary>
        public override void EndReached()
        {
            Program.PC = Position;
        }
    }
}
