using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// peek variable = arrayName index – copies one slot of an array into a variable,
    /// e.g. peek x = nums 5. The index can be an expression.
    /// </summary>
    public class Peek : Array
    {
        private string arrayName = string.Empty;
        private string indexExpression = string.Empty;

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Peek()
        {
        }

        /// <summary>
        /// Checks "variable = arrayName index": the variable and the array must have been
        /// declared, and the index must be a correctly written expression.
        /// </summary>
        /// <param name="parameter">The text after "peek" as one item.</param>
        /// <exception cref="CommandException">Thrown if "=" or a part is missing.</exception>
        /// <exception cref="VarException">Thrown if the variable or array has not been declared, or the variable is an array.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            int equals = text.IndexOf('=');
            if (equals < 0)
            {
                throw new CommandException($"{Name} needs \"variable = array index\", e.g. {Name} x = nums 5");
            }

            string target = text.Substring(0, equals).Trim();
            if (!Program.VariableExists(target))
            {
                throw new VarException($"Variable \"{target}\" has not been declared");
            }

            if (Program.GetVariable(target) is Array)
            {
                throw new VarException($"\"{target}\" is an array: peek needs an int or real variable to copy into");
            }

            (arrayName, indexExpression) = CheckArrayAndIndex(text.Substring(equals + 1));
            VarName = target;
        }

        /// <summary>
        /// Works out the index and copies that slot into the variable.
        /// </summary>
        public override void Execute()
        {
            Program.GetVariable(VarName).SetValue(FindArray(arrayName).GetElement(EvaluateInteger(indexExpression)));
        }
    }
}
