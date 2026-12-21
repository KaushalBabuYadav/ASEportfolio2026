using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for commands that work with variables (int, real, and "name = expression").
    /// The interfaces need it now; the variable commands are added in Feature 2.
    /// </summary>
    public abstract class Evaluation : Command, IEvaluation
    {
        /// <summary>Name of the variable, e.g. "total".</summary>
        public string VarName { get; set; } = string.Empty;

        /// <summary>Current value of the variable.</summary>
        public object Value { get; set; } = 0;

        /// <summary>The expression after the "=", e.g. "total + 1".</summary>
        public string Expression { get; set; } = string.Empty;
    }
}
