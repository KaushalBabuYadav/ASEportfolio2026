namespace BOOSE.Exceptions
{
    /// <summary>
    /// Thrown when an expression is wrong, e.g. "2 +" (nothing after the +), a missing ")",
    /// dividing by zero, or adding a number to true/false.
    /// Added to the BOOSE exception hierarchy for Feature 2; it extends <see cref="StoredProgramException"/>
    /// because working out expressions is the stored program's job.
    /// </summary>
    /// <seealso cref="StoredProgramException" />
    public class ExpressionException : StoredProgramException
    {
        /// <summary>
        /// Creates a new ExpressionException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public ExpressionException(string msg) : base(msg)
        {
        }
    }
}
