using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// end if, end while, end for or end method – closes the innermost open block. At compile time it
    /// checks that the word after "end" matches that block and tells the block where it ends.
    /// At run time it lets the block decide what happens next (see
    /// <see cref="ConditionalCommand.EndReached"/>): an if carries on, a while goes back to
    /// test its condition again and a for counts on to its next value.
    /// </summary>
    public sealed class End : CompoundCommand
    {
        /// <summary>The words that can follow "end".</summary>
        private static readonly string[] BlockWords = { "if", "while", "for", "method" };

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public End()
        {
        }

        /// <summary>The word after "end", e.g. "if". Empty until compiled.</summary>
        public override string BlockType => parameterList.ToLowerInvariant();

        /// <summary>
        /// Checks the word after "end", finds the block it closes (the innermost open block),
        /// takes that block off the block stack and tells it where it ends.
        /// </summary>
        /// <exception cref="CommandException">Thrown if "end" is not followed by if, while, for or method.</exception>
        /// <exception cref="StoredProgramException">Thrown if there is no matching block.</exception>
        protected override void LinkBlock()
        {
            string word = BlockType;
            if (System.Array.IndexOf(BlockWords, word) < 0)
            {
                throw new CommandException("end must be followed by if, while, for or method, e.g. end if");
            }

            ConditionalCommand? open = Program.PeekBlock();
            if (open == null)
            {
                throw new StoredProgramException($"\"end {word}\" has no matching {word}");
            }

            if (open.BlockType != word)
            {
                throw new StoredProgramException($"\"end {word}\" does not match the {open.BlockType} on line {open.OpeningLine}");
            }

            Program.Pop();
            open.Close(this);
            CorrespondingCommand = open;
        }

        /// <summary>
        /// Nothing more to check: the word after end was checked when the block was linked.
        /// </summary>
        /// <param name="parameter">The word after end.</param>
        public override void CheckParameters(string[] parameter)
        {
        }

        /// <summary>
        /// Tells the block this end closes that its end has been reached.
        /// </summary>
        public override void Execute()
        {
            CorrespondingCommand?.EndReached();
        }
    }
}
