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
        /// Splits the text after "int" or "real" into a name and an optional expression
        /// ("radius = 50" gives "radius" and "50"; "width" gives "width" and ""), checks them,
        /// and adds this variable to the program at compile time so that later lines can use it.
        /// The expression is checked first, so "int x = x + 1" is an error when x is new.
        /// </summary>
        /// <param name="declaration">The text after the command word.</param>
        /// <exception cref="CommandException">Thrown if the name is missing or "=" has nothing after it.</exception>
        /// <exception cref="VarException">Thrown if the name is not allowed or is already declared.</exception>
        protected void DeclareVariable(string declaration)
        {
            string text = (declaration ?? string.Empty).Trim();
            int equals = text.IndexOf('=');
            string name = (equals < 0 ? text : text.Substring(0, equals)).Trim();
            string expression = equals < 0 ? string.Empty : text.Substring(equals + 1).Trim();

            if (name.Length == 0)
            {
                throw new CommandException($"{Name} needs a variable name, e.g. {Name} total = 0");
            }

            CheckVariableName(name);
            if (equals >= 0 && expression.Length == 0)
            {
                throw new CommandException($"There is nothing after \"=\" in the declaration of \"{name}\"");
            }

            if (Program.VariableDeclaredInScope(name))
            {
                throw new VarException($"Variable \"{name}\" has already been declared");
            }

            if (expression.Length > 0)
            {
                Program.ValidateExpression(expression);
            }

            VarName = name;
            Expression = expression;
            Program.AddVariable(this);
        }

        /// <summary>
        /// Checks that a variable name is allowed: it starts with a letter or _, then has
        /// only letters, digits or _, and it is not the word true or false.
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

            if (name.Equals("true", StringComparison.OrdinalIgnoreCase) || name.Equals("false", StringComparison.OrdinalIgnoreCase))
            {
                throw new VarException($"\"{name}\" cannot be a variable name because it means true or false");
            }
        }
    }
}
