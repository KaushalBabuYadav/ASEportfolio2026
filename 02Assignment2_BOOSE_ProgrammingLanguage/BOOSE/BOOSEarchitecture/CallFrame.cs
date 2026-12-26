using BOOSE.Commands;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// One method call that has not returned yet: the method that is running and the
    /// program counter to go back to when it reaches "end method".
    /// </summary>
    /// <param name="Method">The method that was called.</param>
    /// <param name="ReturnPC">The index of the command to run after the method finishes (the line after the call).</param>
    public sealed record CallFrame(Method Method, int ReturnPC);
}
