using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// else – the start of the lines of an if that run when its condition is false.
    /// At compile time the else takes the place of its if on the block stack, so the
    /// "end if" closes the else. When the true part of the if has run and the program
    /// reaches the else, it jumps past the end if.
    /// </summary>
    public sealed class Else : CompoundCommand
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Else()
        {
        }

        /// <summary>An else is closed by "end if".</summary>
        public override string BlockType => "if";

        /// <summary>
        /// Finds the if this else belongs to (it must be the innermost open block and must
        /// not already have an else), takes it off the block stack and puts this else on.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if there is no if for this else.</exception>
        protected override void LinkBlock()
        {
            ConditionalCommand? open = Program.PeekBlock();
            if (open == null)
            {
                throw new StoredProgramException("else has no matching if");
            }

            if (open is Else)
            {
                throw new StoredProgramException($"The if on line {open.OpeningLine} already has an else on line {open.LineNumber}");
            }

            if (open is not If ifCommand)
            {
                throw new StoredProgramException($"else must be inside an if, but the {open.BlockType} on line {open.OpeningLine} has not been ended");
            }

            Program.Pop();
            ifCommand.AddElse(this);
            CorrespondingCommand = ifCommand;
            Program.Push(this);
        }

        /// <summary>The line of the if this else belongs to.</summary>
        public override int OpeningLine => CorrespondingCommand?.LineNumber ?? LineNumber;

        /// <summary>
        /// Checks that else has nothing after it.
        /// </summary>
        /// <param name="parameter">The parameters (there should be none).</param>
        /// <exception cref="CommandException">Thrown if there is anything after else.</exception>
        public override void CheckParameters(string[] parameter)
        {
            if (parameter.Length != 0)
            {
                throw new CommandException($"else does not take parameters, but found \"{parameter[0]}\"");
            }
        }

        /// <summary>
        /// Reached only after the true part of the if has run, so jumps past the end if.
        /// </summary>
        public override void Execute()
        {
            JumpPastEnd();
        }
    }
}
