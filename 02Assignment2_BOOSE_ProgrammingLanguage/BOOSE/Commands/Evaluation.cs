using BOOSE.Exceptions;
using BOOSE.Expressions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for commands that hold or change a variable (int, real, array and
    /// "name = expression"). The variable's current value is kept in <see cref="Value"/>.
    /// </summary>
    public abstract class Evaluation : Command, IEvaluation
    {
        /// <summary>Name of the variable, e.g. "total".</summary>
        public string VarName { get; set; } = string.Empty;

        /// <summary>Current value of the variable (an int or a double).</summary>
        public object Value { get; set; } = 0;

        /// <summary>The expression after the "=", e.g. "total + 1".</summary>
        public string Expression { get; set; } = string.Empty;

        /// <summary>
        /// Returns the variable's value so it can be used in an expression.
        /// </summary>
        /// <returns>The value.</returns>
        /// <exception cref="VarException">Thrown if this kind of variable cannot be used in an expression.</exception>
        public virtual BooseValue GetValue()
        {
            return BooseValue.FromObject(Value);
        }

        /// <summary>
        /// Stores a new value in the variable. Derived classes convert it to their own type.
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="VarException">Thrown if the value cannot be stored in this variable.</exception>
        public virtual void SetValue(BooseValue value)
        {
            throw new VarException($"\"{VarName}\" cannot be given a value");
        }

        /// <summary>
        /// Checks that a variable name is allowed: it starts with a letter or _ and then has
        /// only letters, digits or _.
        /// </summary>
        /// <param name="name">The name to check.</param>
        /// <exception cref="VarException">Thrown if the name is not allowed.</exception>
        protected static void CheckVariableName(string name)
        {
            bool valid = name.Length > 0
                && (char.IsLetter(name[0]) || name[0] == '_')
                && name.All(c => char.IsLetterOrDigit(c) || c == '_');
            if (!valid)
            {
                throw new VarException($"\"{name}\" is not a valid variable name");
            }
        }
    }
}
