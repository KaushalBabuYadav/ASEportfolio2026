using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for all BOOSE commands (the Command design pattern: each line
    /// of a program becomes an object that the <see cref="StoredProgram"/> can execute later).
    /// It stores the command's parameter list, splits it into separate parameters,
    /// checks them when the program is compiled, and adds itself to the program.
    /// </summary>
    public abstract class Command : ICommand
    {
        /// <summary>The program this command belongs to.</summary>
        protected StoredProgram? program;

        /// <summary>The raw parameter list, e.g. "100,150".</summary>
        protected string parameterList = string.Empty;

        /// <summary>The parameters after splitting at the commas, e.g. { "100", "150" }.</summary>
        protected string[] parameters = System.Array.Empty<string>();

        /// <summary>
        /// Blank constructor; commands are made by a <see cref="CommandFactory"/>.
        /// </summary>
        protected Command()
        {
            Name = GetType().Name.ToLowerInvariant();
        }

        /// <summary>
        /// The command word used in the program, e.g. "moveto" or "pen".
        /// Set by the <see cref="CommandFactory"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Line number of this command in the program text (1 for the first line).
        /// Set by the <see cref="Parser"/> and used in error messages.
        /// </summary>
        public int LineNumber { get; set; }

        /// <summary>The program this command belongs to.</summary>
        /// <exception cref="CommandException">Thrown if Set() has not been called yet.</exception>
        public StoredProgram Program
        {
            get => program ?? throw new CommandException($"{Name} has not been added to a program");
            set => program = value;
        }

        /// <summary>The raw parameter list, e.g. "100,150".</summary>
        public string ParameterList => parameterList;

        /// <summary>The parameters after splitting at the commas.</summary>
        public string[] Parameters
        {
            get => parameters;
            set => parameters = value ?? System.Array.Empty<string>();
        }

        /// <summary>
        /// Connects the command to its program and stores its parameter list.
        /// </summary>
        /// <param name="Program">The program this command belongs to.</param>
        /// <param name="Params">The text after the command word, e.g. "100,150".</param>
        public virtual void Set(StoredProgram Program, string Params)
        {
            program = Program;
            parameterList = (Params ?? string.Empty).Trim();
        }

        /// <summary>
        /// Splits the parameter list, checks the parameters (a syntax check, so errors are
        /// found before the program runs) and adds this command to its program.
        /// </summary>
        /// <exception cref="CommandException">Thrown if the parameters are wrong.</exception>
        public virtual void Compile()
        {
            ProcessParameters(parameterList);
            CheckParameters(parameters);
            Program.Add(this);
        }

        /// <summary>
        /// Carries out the command. Derived commands override this to do their job.
        /// </summary>
        public abstract void Execute();

        /// <summary>
        /// Checks the parameters and throws a <see cref="CommandException"/> if they are wrong.
        /// </summary>
        /// <param name="parameter">The parameters after splitting.</param>
        public abstract void CheckParameters(string[] parameter);

        /// <summary>
        /// Splits a comma-separated parameter list into separate, trimmed parameters
        /// and stores them in <see cref="Parameters"/>. An empty list gives no parameters.
        /// </summary>
        /// <param name="ParameterList">The raw parameter list, e.g. "100, 150".</param>
        /// <returns>The number of parameters.</returns>
        public virtual int ProcessParameters(string ParameterList)
        {
            if (string.IsNullOrWhiteSpace(ParameterList))
            {
                parameters = System.Array.Empty<string>();
            }
            else
            {
                parameters = ParameterList.Split(',').Select(p => p.Trim()).ToArray();
            }

            return parameters.Length;
        }

        /// <summary>
        /// Checks at compile time that a parameter is a correctly written expression whose
        /// variables have all been declared, e.g. "150", "radius" or "2 * radius".
        /// </summary>
        /// <param name="parameter">One parameter.</param>
        /// <exception cref="ExpressionException">Thrown if the expression is badly written.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that has not been declared.</exception>
        protected virtual void CheckIntegerParameter(string parameter)
        {
            if (string.IsNullOrWhiteSpace(parameter))
            {
                throw new CommandException($"A parameter of {Name} is empty");
            }

            Program.ValidateExpression(parameter);
        }

        /// <summary>
        /// Works out the whole-number value of a parameter when the command runs.
        /// A real value is cut down to its whole part (7.9 becomes 7).
        /// </summary>
        /// <param name="parameter">One parameter, e.g. "150" or "2 * radius".</param>
        /// <returns>Its value.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is not a number.</exception>
        protected virtual int EvaluateInteger(string parameter)
        {
            return Program.Evaluate(parameter).AsInt();
        }

        /// <summary>
        /// The command as it would appear in a program, e.g. "moveto 100,150".
        /// </summary>
        /// <returns>The command word and its parameter list.</returns>
        public override string ToString()
        {
            return $"{Name} {parameterList}".Trim();
        }
    }
}
