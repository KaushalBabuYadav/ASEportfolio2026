using System.Text.RegularExpressions;
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// for count = from to to step step – runs the lines up to the matching "end for" once for
    /// each value of the loop variable, from the first value to the last value (both included).
    /// The step is optional (1 if left out) and can be negative to count down, e.g.
    /// for count = 20 to 1 step -2. The loop variable is an int; if it has not been declared,
    /// the for declares it.
    /// </summary>
    public sealed class For : ConditionalCommand
    {
        /// <summary>
        /// Matches "name = from to to" with an optional "step step". Each part can be an expression.
        /// </summary>
        private static readonly Regex ForPattern = new Regex(
            @"^(?<name>[A-Za-z_]\w*)\s*=\s*(?<from>.+?)\s+to\s+(?<to>.+?)(?:\s+step\s+(?<step>.+))?$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public For()
        {
        }

        /// <summary>A for is closed by "end for".</summary>
        public override string BlockType => "for";

        /// <summary>The loop variable (an <see cref="Int"/>), set at compile time.</summary>
        public Int? LoopControlV { get; private set; }

        /// <summary>The expression for the first value, e.g. "1".</summary>
        public string FromExpression { get; private set; } = string.Empty;

        /// <summary>The expression for the last value, e.g. "20".</summary>
        public string ToExpression { get; private set; } = string.Empty;

        /// <summary>The expression for the step, e.g. "-2" ("1" if no step was given).</summary>
        public string StepExpression { get; private set; } = "1";

        /// <summary>The first value, worked out when the loop starts.</summary>
        public int From { get; private set; }

        /// <summary>The last value, worked out when the loop starts.</summary>
        public int To { get; private set; }

        /// <summary>The step, worked out when the loop starts.</summary>
        public int Step { get; private set; } = 1;

        /// <summary>
        /// Splits "count = 1 to 10 step 2" into its parts, checks each expression, and finds
        /// the loop variable or declares it as a new int.
        /// </summary>
        /// <param name="parameter">The text after "for" as one item.</param>
        /// <exception cref="CommandException">Thrown if the line is not in the form "for name = from to to [step step]".</exception>
        /// <exception cref="VarException">Thrown if the loop variable exists but is not an int, or an expression uses an undeclared variable.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string text = parameter.Length == 0 ? string.Empty : parameter[0];
            Match match = ForPattern.Match(text);
            if (!match.Success)
            {
                throw new CommandException("for must be written like: for count = 1 to 10 step 2");
            }

            string name = match.Groups["name"].Value;
            CheckVariableName(name);
            FromExpression = match.Groups["from"].Value.Trim();
            ToExpression = match.Groups["to"].Value.Trim();
            StepExpression = match.Groups["step"].Success ? match.Groups["step"].Value.Trim() : "1";

            Program.ValidateExpression(FromExpression);
            Program.ValidateExpression(ToExpression);
            Program.ValidateExpression(StepExpression);

            if (Program.VariableExists(name))
            {
                LoopControlV = Program.GetVariable(name) as Int
                    ?? throw new VarException($"The loop variable \"{name}\" must be an int");
            }
            else
            {
                var loopVariable = new Int { VarName = name, LineNumber = LineNumber };
                loopVariable.Set(Program, name);
                Program.AddVariable(loopVariable);
                LoopControlV = loopVariable;
            }

            VarName = name;
            Expression = text.Trim();
        }

        /// <summary>
        /// Starts the loop: works out the first value, last value and step (they can use
        /// variables), sets the loop variable to the first value, and jumps past the end for
        /// if the loop should not run at all.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the step is 0, because the loop would never end.</exception>
        public override void Execute()
        {
            From = EvaluateInteger(FromExpression);
            To = EvaluateInteger(ToExpression);
            Step = EvaluateInteger(StepExpression);
            if (Step == 0)
            {
                throw new CommandException("The step of a for loop cannot be 0");
            }

            LoopControlV!.SetValue(BooseValue.FromInt(From));
            if (!InRange(From))
            {
                JumpPastEnd();
            }
        }

        /// <summary>
        /// At the end for, adds the step to the loop variable. If the new value is still in
        /// range, goes back to the first line inside the loop; otherwise the loop finishes.
        /// </summary>
        public override void EndReached()
        {
            long next = (long)LoopControlV!.GetValue().AsInt() + Step;
            if (next < int.MinValue || next > int.MaxValue)
            {
                Condition = false;
                return;
            }

            LoopControlV.SetValue(BooseValue.FromInt((int)next));
            if (InRange((int)next))
            {
                Program.PC = Position + 1;
            }
        }

        /// <summary>
        /// Returns true if a value has not gone past the last value yet (counting up for a
        /// positive step, down for a negative step), and stores it in <see cref="ConditionalCommand.Condition"/>.
        /// </summary>
        /// <param name="value">The loop variable's value.</param>
        /// <returns>True if the loop should run for this value.</returns>
        private bool InRange(int value)
        {
            Condition = Step > 0 ? value <= To : value >= To;
            return Condition;
        }
    }
}
