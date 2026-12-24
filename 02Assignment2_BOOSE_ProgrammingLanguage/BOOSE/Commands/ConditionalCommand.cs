using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for the commands that start or belong to a block of lines: if, else,
    /// while, for and end. It extends <see cref="Boolean"/> because the result of the
    /// block's condition is a true/false value (kept in <see cref="Boolean.BoolValue"/>).
    /// <para>
    /// At compile time each command records its <see cref="Position"/> in the program, and
    /// blocks are matched with a stack in the <see cref="StoredProgram"/>: if, while and for
    /// are pushed, and "end" pops the block it closes and tells it where the end is
    /// (<see cref="EndPosition"/>). At run time the commands change the program counter
    /// (PC) to jump past a block or back to its start.
    /// </para>
    /// </summary>
    public abstract class ConditionalCommand : Boolean
    {
        /// <summary>Index of this command in the program (0 for the first command).</summary>
        public int Position { get; protected set; }

        /// <summary>
        /// Index of the command that closes this block (its "end", or the "else" of an if).
        /// Set at compile time when that command is reached.
        /// </summary>
        public int EndPosition { get; set; } = -1;

        /// <summary>The result of the condition the last time it was tested.</summary>
        public bool Condition
        {
            get => BoolValue;
            protected set => BoolValue = value;
        }

        /// <summary>
        /// The word that must follow "end" to close this block: "if", "while" or "for".
        /// </summary>
        public abstract string BlockType { get; }

        /// <summary>
        /// The line number of the command that opened this block, used in error messages
        /// (for an else it is the line of its if).
        /// </summary>
        public virtual int OpeningLine => LineNumber;

        /// <summary>
        /// Keeps everything after the command word as one parameter, because a condition
        /// such as "height > 50" or a for line such as "count = 1 to 10" has no commas.
        /// </summary>
        /// <param name="ParameterList">The text after the command word.</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? System.Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Adds the command to the program, links it into the block structure and then
        /// checks its parameters. The command is linked before its parameters are checked,
        /// so a mistake in a condition does not also cause a confusing "end" error later.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the parameters are wrong.</exception>
        /// <exception cref="StoredProgramException">Thrown if the block structure is wrong.</exception>
        public override void Compile()
        {
            ProcessParameters(parameterList);
            Position = Program.Add(this);
            LinkBlock();
            CheckParameters(parameters);
        }

        /// <summary>
        /// Links this command into the block structure at compile time. By default the
        /// command starts a new block, so it is pushed onto the program's block stack.
        /// </summary>
        protected virtual void LinkBlock()
        {
            Program.Push(this);
        }

        /// <summary>
        /// Called at compile time by the command that closes this block (an end, or an else
        /// for an if). Records where the block finishes so the block can jump there when it runs.
        /// </summary>
        /// <param name="closer">The command that closes this block.</param>
        public virtual void Close(ConditionalCommand closer)
        {
            EndPosition = closer.Position;
        }

        /// <summary>
        /// Called at run time when the "end" of this block is reached. By default nothing
        /// happens and the program carries on after the end (used by if).
        /// </summary>
        public virtual void EndReached()
        {
        }

        /// <summary>
        /// Checks at compile time that a condition is present and correctly written,
        /// and that every variable it uses has been declared.
        /// </summary>
        /// <param name="condition">The condition, e.g. "height > 50".</param>
        /// <exception cref="CommandException">Thrown if there is no condition.</exception>
        /// <exception cref="ExpressionException">Thrown if the condition is badly written.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that has not been declared.</exception>
        protected void CheckCondition(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition))
            {
                throw new CommandException($"{Name} needs a condition, e.g. {Name} height > 50");
            }

            Program.ValidateExpression(condition);
            Expression = condition.Trim();
        }

        /// <summary>
        /// Works out the condition at run time and stores the result in <see cref="Condition"/>.
        /// </summary>
        /// <returns>True if the condition is true.</returns>
        /// <exception cref="ExpressionException">Thrown if the condition does not give true or false.</exception>
        protected bool TestCondition()
        {
            BooseValue result = Program.Evaluate(Expression);
            if (result.Kind != ValueKind.Bool)
            {
                throw new ExpressionException($"The condition \"{Expression}\" gives {result}, not true or false");
            }

            Condition = result.AsBool();
            return Condition;
        }

        /// <summary>
        /// Moves the program counter so the next command run is the one after this
        /// block's end (or after the else of an if).
        /// </summary>
        protected void JumpPastEnd()
        {
            Program.PC = EndPosition + 1;
        }
    }
}
