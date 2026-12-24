using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// boolean name or boolean name = expression – declares a true/false variable,
    /// e.g. boolean big = radius > 50. Without an expression the variable starts as false.
    /// It is also the base class of <see cref="ConditionalCommand"/> (if, while and for),
    /// which keep the true/false result of their condition in <see cref="BoolValue"/>.
    /// </summary>
    public class Boolean : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Boolean()
        {
            Value = false;
        }

        /// <summary>The current value as a C# bool.</summary>
        public bool BoolValue
        {
            get => Value is bool b && b;
            set => Value = value;
        }

        /// <summary>
        /// Keeps everything after "boolean" as one parameter (the name and the optional expression).
        /// </summary>
        /// <param name="ParameterList">The text after "boolean".</param>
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
        /// Gives the variable its starting value: the expression's value, or false.
        /// </summary>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the expression is not true or false.</exception>
        public override void Execute()
        {
            SetValue(Expression.Length == 0 ? BooseValue.FromBool(false) : Program.Evaluate(Expression));
        }

        /// <summary>
        /// Stores a true/false value. Numbers and text are not allowed.
        /// </summary>
        /// <param name="value">The new value.</param>
        /// <exception cref="Exceptions.ExpressionException">Thrown if the value is not true or false.</exception>
        public override void SetValue(BooseValue value)
        {
            BoolValue = value.AsBool();
        }
    }
}
