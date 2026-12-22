using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// int name or int name = expression – declares a whole-number variable, e.g. int radius = 50.
    /// Without an expression the variable starts at 0. A real value is cut down to its whole part.
    /// </summary>
    public class Int : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Int()
        {
            Value = 0;
        }

        /// <summary>
        /// Keeps everything after "int" as one parameter (the name and the optional expression).
        /// </summary>
        /// <param name="ParameterList">The text after "int".</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? System.Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks the declaration and adds the variable to the program (see <see cref="Evaluation.DeclareVariable"/>).
        /// </summary>
        /// <param name="parameter">The declaration as one item.</param>
        public override void CheckParameters(string[] parameter)
        {
            DeclareVariable(parameter.Length == 0 ? string.Empty : parameter[0]);
        }

        /// <summary>
        /// Gives the variable its starting value: the expression's value, or 0.
        /// </summary>
        public override void Execute()
        {
            SetValue(Expression.Length == 0 ? BooseValue.FromInt(0) : Program.Evaluate(Expression));
        }

        /// <summary>
        /// Stores a value as a whole number (7.9 becomes 7).
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the value is not a number.</exception>
        public override void SetValue(BooseValue value)
        {
            Value = value.AsInt();
        }
    }
}
