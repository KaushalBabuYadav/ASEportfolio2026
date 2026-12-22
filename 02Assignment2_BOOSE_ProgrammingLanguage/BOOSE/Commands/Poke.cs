using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// poke arrayName index = value – stores a value in one slot of an array,
    /// e.g. poke nums 5 = 99. The index and the value can be expressions.
    /// </summary>
    public class Poke : Array
    {
        private string arrayName = string.Empty;
        private string indexExpression = string.Empty;

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Poke()
        {
        }

        /// <summary>
        /// Checks "arrayName index = value": the array must have been declared, and the
        /// index and value must be correctly written expressions.
        /// </summary>
        /// <param name="parameter">The text after "poke" as one item.</param>
        /// <exception cref="CommandException">Thrown if "=" or a part is missing.</exception>
        /// <exception cref="VarException">Thrown if the array has not been declared or is not an array.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            int equals = text.IndexOf('=');
            if (equals < 0 || text.Substring(equals + 1).Trim().Length == 0)
            {
                throw new CommandException($"{Name} needs \"array index = value\", e.g. {Name} nums 5 = 99");
            }

            (arrayName, indexExpression) = CheckArrayAndIndex(text.Substring(0, equals));
            Expression = text.Substring(equals + 1).Trim();
            Program.ValidateExpression(Expression);
        }

        /// <summary>
        /// Works out the index and the value and stores the value in that slot.
        /// </summary>
        public override void Execute()
        {
            FindArray(arrayName).SetElement(EvaluateInteger(indexExpression), Program.Evaluate(Expression));
        }
    }
}
