namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for the block commands that are written as a command word and a condition
    /// (if, while), and for the commands that close a block (else, end). It adds
    /// <see cref="CorrespondingCommand"/>, the other half of the block: for an else it is
    /// its if, and for an end it is the if, else, while or for that the end closes.
    /// </summary>
    public abstract class CompoundCommand : ConditionalCommand
    {
        /// <summary>
        /// The command at the other end of the block (set at compile time), or null.
        /// </summary>
        public ConditionalCommand? CorrespondingCommand { get; protected set; }

        /// <summary>
        /// Checks the condition (see <see cref="ConditionalCommand.CheckCondition"/>).
        /// </summary>
        /// <param name="parameter">The condition as one item.</param>
        public override void CheckParameters(string[] parameter)
        {
            CheckCondition(parameter.Length == 0 ? string.Empty : parameter[0]);
        }
    }
}
