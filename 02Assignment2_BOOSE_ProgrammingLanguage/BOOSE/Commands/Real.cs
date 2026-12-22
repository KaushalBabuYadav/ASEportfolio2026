using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// real name or real name = expression – declares a variable that can hold a number with
    /// a decimal part, e.g. real pi = 3.14159. Without an expression the variable starts at 0.0.
    /// </summary>
    public class Real : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Real()
        {
            Value = 0.0;
        }

        /// <summary>
        /// Keeps everything after "real" as one parameter (the name and the optional expression).
        /// </summary>
        /// <param name="ParameterList">The text after "real".</param>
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
        /// Gives the variable its starting value: the expression's value, or 0.0.
        /// </summary>
        public override void Execute()
        {
            SetValue(Expression.Length == 0 ? BooseValue.FromReal(0.0) : Program.Evaluate(Expression));
        }

        /// <summary>
        /// Stores a value as a real (5 becomes 5.0).
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the value is not a number.</exception>
        public override void SetValue(BooseValue value)
        {
            Value = value.AsReal();
        }
    }
}
