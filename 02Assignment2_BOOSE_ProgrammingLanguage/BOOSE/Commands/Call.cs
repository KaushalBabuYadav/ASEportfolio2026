using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// call name value value … – runs a method that was declared earlier, e.g. call testMethod 10 15.
    /// The values (which can be expressions) are separated by spaces, or by commas, and there
    /// must be one for each of the method's parameters (see <see cref="SplitArguments"/>). When the method reaches "end method",
    /// the program carries on with the line after the call.
    /// </summary>
    public sealed class Call : CompoundCommand
    {
        private string[] argumentExpressions = System.Array.Empty<string>();

        /// <summary>
        /// Blank constructor for the <see cref="CommandFactory"/>.
        /// </summary>
        public Call()
        {
        }

        /// <summary>A call is not a block, so this is never used by "end".</summary>
        public override string BlockType => "call";

        /// <summary>The method this call runs, found at compile time.</summary>
        public Method? Target { get; private set; }

        /// <summary>The expressions for the values passed to the method's parameters.</summary>
        public IReadOnlyList<string> ArgumentExpressions => argumentExpressions;

        /// <summary>
        /// A call does not start or end a block, so it is not put on the block stack.
        /// </summary>
        protected override void LinkBlock()
        {
        }

        /// <summary>
        /// Finds the method (it must already have been declared), splits the values and checks
        /// there is one value for each parameter and that each value is a correct expression.
        /// </summary>
        /// <param name="parameter">The text after "call" as one item.</param>
        /// <exception cref="CommandException">Thrown if there is no method name or the number of values is wrong.</exception>
        /// <exception cref="StoredProgramException">Thrown if there is no method with that name.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            if (text.Length == 0)
            {
                throw new CommandException("call needs a method name, e.g. call testMethod 10 15");
            }

            int space = text.IndexOfAny(new[] { ' ', '\t' });
            string name = space < 0 ? text : text.Substring(0, space);
            string rest = space < 0 ? string.Empty : text.Substring(space + 1).Trim();

            if (!Program.MethodExists(name))
            {
                throw new StoredProgramException($"There is no method called \"{name}\" (a method must be declared before it is called)");
            }

            Target = Program.GetMethod(name);
            argumentExpressions = SplitArguments(rest);

            int needed = Target.ParameterVariables.Count;
            if (argumentExpressions.Length != needed)
            {
                string values = needed == 1 ? "1 value" : $"{needed} values";
                string given = argumentExpressions.Length == 1 ? "1 was given" : $"{argumentExpressions.Length} were given";
                throw new CommandException($"\"{name}\" needs {values} but {given}");
            }

            foreach (string argument in argumentExpressions)
            {
                Program.ValidateExpression(argument);
            }
        }

        /// <summary>
        /// Works out the values (using the caller's variables), saves the current values of the
        /// method's local variables and remembers where to come back to, gives each parameter
        /// its value and jumps to the first line inside the method. Saving the values means a
        /// method can call itself (recursion) without losing the outer call's values.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if there are already <see cref="StoredProgram.MaxCallDepth"/> calls that have not returned.</exception>
        public override void Execute()
        {
            if (Program.CallDepth >= Program.MaxCallDepth)
            {
                throw new StoredProgramException($"There are more than {Program.MaxCallDepth} calls inside calls, so \"{Target!.MethodName}\" may be calling itself forever");
            }

            BooseValue[] values = argumentExpressions.Select(a => Program.Evaluate(a)).ToArray();
            var saved = Target!.LocalVariableObjects.ToDictionary(v => v, v => v.Value);
            Program.PushCall(new CallFrame(Target!, Program.PC, saved));
            for (int i = 0; i < values.Length; i++)
            {
                Target!.ParameterVariables[i].SetValue(values[i]);
            }

            Program.PC = Target!.Position + 1;
        }

        /// <summary>
        /// Splits the values. If there are commas, the values are split at the commas.
        /// Otherwise they are split at spaces, but only where one value clearly ends and the
        /// next begins (a name, number, text or ")" followed by a name, number, text or "("), so
        /// "call m 10 15" gives two values but "call m i * 10" gives one. Commas and spaces
        /// inside brackets or text do not split.
        /// </summary>
        /// <param name="text">The text after the method name.</param>
        /// <returns>The value expressions (empty if there are none).</returns>
        public static string[] SplitArguments(string text)
        {
            var values = new List<string>();
            var current = new System.Text.StringBuilder();
            bool useCommas = HasTopLevelComma(text);
            int depth = 0;
            bool inText = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '"')
                {
                    inText = !inText;
                }
                else if (!inText && c == '(')
                {
                    depth++;
                }
                else if (!inText && c == ')')
                {
                    depth--;
                }

                bool split = false;
                if (!inText && depth == 0)
                {
                    if (useCommas)
                    {
                        split = c == ',';
                    }
                    else if (char.IsWhiteSpace(c))
                    {
                        int next = i;
                        while (next < text.Length && char.IsWhiteSpace(text[next]))
                        {
                            next++;
                        }

                        string sofar = current.ToString().TrimEnd();
                        split = sofar.Length > 0 && next < text.Length && EndsValue(sofar[sofar.Length - 1]) && StartsValue(text[next]);
                    }
                }

                if (split)
                {
                    values.Add(current.ToString().Trim());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            if (current.ToString().Trim().Length > 0 || values.Count > 0)
            {
                values.Add(current.ToString().Trim());
            }

            return values.ToArray();
        }

        private static bool HasTopLevelComma(string text)
        {
            int depth = 0;
            bool inText = false;
            foreach (char c in text)
            {
                if (c == '"')
                {
                    inText = !inText;
                }
                else if (!inText && c == '(')
                {
                    depth++;
                }
                else if (!inText && c == ')')
                {
                    depth--;
                }
                else if (!inText && depth == 0 && c == ',')
                {
                    return true;
                }
            }

            return false;
        }

        private static bool EndsValue(char c) => char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == ')' || c == '"';

        private static bool StartsValue(char c) => char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == '(' || c == '"';
    }
}
