using BOOSE.Commands;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// One method call that has not returned yet: the method that is running, the program
    /// counter to go back to when it reaches "end method", and the values its local variables
    /// had before the call. Those values are put back when the call returns, so if a method
    /// calls itself, the outer call's parameters and local variables are not lost.
    /// </summary>
    /// <param name="Method">The method that was called.</param>
    /// <param name="ReturnPC">The index of the command to run after the method finishes (the line after the call).</param>
    /// <param name="SavedValues">Each local variable of the method and the value it had before the call.</param>
    public sealed record CallFrame(Method Method, int ReturnPC, IReadOnlyDictionary<Evaluation, object> SavedValues)
    {
        /// <summary>
        /// Creates a frame with no saved values.
        /// </summary>
        /// <param name="method">The method that was called.</param>
        /// <param name="returnPC">The index of the command to run after the method finishes.</param>
        public CallFrame(Method method, int returnPC)
            : this(method, returnPC, new Dictionary<Evaluation, object>())
        {
        }

        /// <summary>
        /// Puts every saved local variable back to the value it had before the call.
        /// </summary>
        public void RestoreValues()
        {
            foreach (KeyValuePair<Evaluation, object> saved in SavedValues)
            {
                saved.Key.Value = saved.Value;
            }
        }
    }
}
