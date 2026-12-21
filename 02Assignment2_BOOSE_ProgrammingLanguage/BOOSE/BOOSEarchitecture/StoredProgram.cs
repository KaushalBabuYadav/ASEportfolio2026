using System.Collections;
using System.Globalization;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// A compiled BOOSE program: the list of <see cref="Command"/> objects made by the
    /// <see cref="Parser"/>, a program counter (PC) pointing at the next command, the
    /// program's variables, and the canvas it draws on. <see cref="Run"/> executes the commands.
    /// </summary>
    public class StoredProgram : IStoredProgram, IEnumerable<Command>
    {
        private readonly List<Command> commands = new List<Command>();
        private readonly Dictionary<string, Evaluation> variables = new Dictionary<string, Evaluation>();

        /// <summary>
        /// Creates an empty program that draws on the given canvas.
        /// </summary>
        /// <param name="canvas">The canvas the program's drawing commands use.</param>
        /// <exception cref="ArgumentNullException">Thrown if canvas is null.</exception>
        public StoredProgram(ICanvas canvas)
        {
            Canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        }

        /// <summary>The canvas the program draws on.</summary>
        public ICanvas Canvas { get; }

        /// <summary>Program counter: the index of the next command to execute.</summary>
        public virtual int PC { get; set; }

        /// <summary>Number of commands in the program.</summary>
        public int Count => commands.Count;

        /// <summary>
        /// Gets the command at the given index.
        /// </summary>
        /// <param name="index">Index from 0.</param>
        /// <returns>The command.</returns>
        public Command this[int index] => commands[index];

        /// <summary>
        /// Adds a command to the end of the program.
        /// </summary>
        /// <param name="C">The command to add.</param>
        /// <returns>The index at which it was added.</returns>
        public virtual int Add(Command C)
        {
            commands.Add(C);
            return commands.Count - 1;
        }

        /// <summary>
        /// Adds (or replaces) a variable.
        /// </summary>
        /// <param name="Variable">The variable to add.</param>
        public virtual void AddVariable(Evaluation Variable)
        {
            variables[Variable.VarName] = Variable;
        }

        /// <summary>
        /// Returns true if a variable with this name has been declared.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool VariableExists(string varName)
        {
            return variables.ContainsKey(varName.Trim());
        }

        /// <summary>
        /// Returns the value of a variable as a string.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>Its value, e.g. "42".</returns>
        /// <exception cref="StoredProgramException">Thrown if the variable does not exist.</exception>
        public virtual string GetVarValue(string varName)
        {
            if (!variables.TryGetValue(varName.Trim(), out Evaluation? variable))
            {
                throw new StoredProgramException($"Variable \"{varName.Trim()}\" does not exist");
            }

            return Convert.ToString(variable.Value, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        /// <summary>
        /// Returns true if the text is something to work out (not just a literal number).
        /// </summary>
        /// <param name="expression">The text to test.</param>
        /// <returns>True if it is an expression.</returns>
        public virtual bool IsExpression(string expression)
        {
            return !double.TryParse(expression.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        }

        /// <summary>
        /// Works out the value of an expression. In Feature 1 this handles a literal number
        /// or a single variable name; full expressions are added in Feature 2.
        /// </summary>
        /// <param name="Exp">The expression.</param>
        /// <returns>The result as a string.</returns>
        /// <exception cref="StoredProgramException">Thrown if it cannot be worked out.</exception>
        public virtual string EvaluateExpression(string Exp)
        {
            string expression = Exp.Trim();
            if (!IsExpression(expression))
            {
                return expression;
            }

            if (VariableExists(expression))
            {
                return GetVarValue(expression);
            }

            throw new StoredProgramException($"Cannot evaluate \"{expression}\"");
        }

        /// <summary>
        /// Sets the program counter back to the first command.
        /// </summary>
        public virtual void ResetProgram()
        {
            PC = 0;
        }

        /// <summary>
        /// Returns true if there are commands left to execute.
        /// </summary>
        /// <returns>True if the program counter has not reached the end.</returns>
        public virtual bool Commandsleft()
        {
            return PC < commands.Count;
        }

        /// <summary>
        /// Runs the program from the first command to the end. If a command fails, the
        /// program stops and a <see cref="StoredProgramException"/> reports the line number
        /// and the problem (a run-time error).
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown when a command fails at run time.</exception>
        public virtual void Run()
        {
            ResetProgram();
            while (Commandsleft())
            {
                Command command = commands[PC];
                PC++;
                try
                {
                    command.Execute();
                }
                catch (StoredProgramException)
                {
                    throw;
                }
                catch (BOOSEException e)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): {e.Message}");
                }
            }
        }

        /// <summary>
        /// Removes all commands and variables and resets the program counter.
        /// </summary>
        public virtual void Clear()
        {
            commands.Clear();
            variables.Clear();
            PC = 0;
        }

        /// <summary>
        /// Returns an enumerator over the commands in order.
        /// </summary>
        /// <returns>The enumerator.</returns>
        public IEnumerator<Command> GetEnumerator()
        {
            return commands.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
