using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// name = expression – gives a declared variable a new value, e.g. width = 2 * radius.
    /// The <see cref="BOOSEarchitecture.Parser"/> recognises these lines and asks the
    /// <see cref="BOOSEarchitecture.CommandFactory"/> for the command "=", passing the whole line.
    /// </summary>
    public class Assignment : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Assignment()
        {
        }

        /// <summary>
        /// Keeps the whole line ("width = 2 * radius") as one parameter.
        /// </summary>
        /// <param name="ParameterList">The whole assignment line.</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? System.Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Splits the line at the first "=", and checks that the variable has been declared
        /// and that the expression is correctly written.
        /// </summary>
        /// <param name="parameter">The whole line as one item.</param>
        /// <exception cref="CommandException">Thrown if there is no "=" or nothing after it.</exception>
        /// <exception cref="VarException">Thrown if the variable has not been declared.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            int equals = text.IndexOf('=');
            if (equals < 0)
            {
                throw new CommandException("An assignment needs \"=\", e.g. width = 2 * radius");
            }

            string name = text.Substring(0, equals).Trim();
            string expression = text.Substring(equals + 1).Trim();
            if (expression.Length == 0)
            {
                throw new CommandException($"There is nothing after \"=\" in the assignment to \"{name}\"");
            }

            if (!Program.VariableExists(name))
            {
                throw new VarException($"Variable \"{name}\" has not been declared");
            }

            Program.ValidateExpression(expression);
            VarName = name;
            Expression = expression;
        }

        /// <summary>
        /// Works out the expression and stores it in the variable (which converts it to int or real).
        /// </summary>
        public override void Execute()
        {
            Program.GetVariable(VarName).SetValue(Program.Evaluate(Expression));
        }
    }
}
