namespace BOOSE.Commands
{
    /// <summary>
    /// if condition – runs the lines up to the matching "else" or "end if" only when the
    /// condition is true. If there is an else, the lines between else and end if run
    /// only when the condition is false. Ifs can be nested inside ifs and loops.
    /// </summary>
    public sealed class If : CompoundCommand
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public If()
        {
        }

        /// <summary>An if is closed by "end if".</summary>
        public override string BlockType => "if";

        /// <summary>The else of this if, or null if it has none.</summary>
        public Else? ElseCommand { get; private set; }

        /// <summary>
        /// Called at compile time by an else: the if's true part now ends at the else.
        /// </summary>
        /// <param name="elseCommand">The else of this if.</param>
        public void AddElse(Else elseCommand)
        {
            ElseCommand = elseCommand;
            Close(elseCommand);
        }

        /// <summary>
        /// Tests the condition. If it is false, jumps past the else (or past the end if).
        /// </summary>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the condition does not give true or false.</exception>
        public override void Execute()
        {
            if (!TestCondition())
            {
                JumpPastEnd();
            }
        }
    }
}
