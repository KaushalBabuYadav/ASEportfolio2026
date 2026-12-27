using System.Text.RegularExpressions;
using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// method type name type param, type param … end method – declares a method, e.g.
    /// method int testMethod int one, int two. The type (int or real) is the type of the value
    /// the method gives back, and the parameters are optional. The value is given back in a
    /// global variable with the method's name (see <see cref="ReturnVariable"/>).
    /// <para>
    /// At compile time the method is added to the program's table of methods, and every variable
    /// declared between "method" and "end method" (including the parameters) is local to the
    /// method. When the program runs and reaches the method, its lines are skipped: they only
    /// run when the method is called with <see cref="Call"/>, and at "end method" the program
    /// goes back to the line after the call.
    /// </para>
    /// </summary>
    public class Method : CompoundCommand
    {
        /// <summary>
        /// Matches "type name" followed by an optional parameter list.
        /// </summary>
        private static readonly Regex HeaderPattern = new Regex(
            @"^(?<type>[A-Za-z]+)\s+(?<name>[A-Za-z_]\w*)(?:\s+(?<params>.+))?$",
            RegexOptions.Compiled);

        private readonly List<Evaluation> parameterVariables = new List<Evaluation>();
        private readonly List<Evaluation> localVariables = new List<Evaluation>();

        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Method()
        {
        }

        /// <summary>A method is closed by "end method".</summary>
        public override string BlockType => "method";

        /// <summary>The method's name, e.g. "testMethod".</summary>
        public string MethodName { get; private set; } = string.Empty;

        /// <summary>The type of the value the method gives back: "int" or "real".</summary>
        public string Type { get; private set; } = string.Empty;

        /// <summary>
        /// The global variable with the same name as the method, which holds the value the
        /// method gives back (e.g. testMethod = one * two inside the method, then write testMethod
        /// after the call). It is an <see cref="Int"/> or a <see cref="Real"/> to match <see cref="Type"/>.
        /// </summary>
        public Evaluation? ReturnVariable { get; private set; }

        /// <summary>The parameters in order (each an <see cref="Int"/> or <see cref="Real"/>).</summary>
        public IReadOnlyList<Evaluation> ParameterVariables => parameterVariables;

        /// <summary>
        /// The names of the method's local variables (its parameters and every variable declared
        /// inside it).
        /// </summary>
        public string[] LocalVariables => localVariables.Select(v => v.VarName).ToArray();

        /// <summary>
        /// The method's local variable objects (its parameters and every variable declared inside it),
        /// so a call can save and restore their values.
        /// </summary>
        public IReadOnlyList<Evaluation> LocalVariableObjects => localVariables;

        /// <summary>
        /// Records a variable declared inside this method. Called by the program when a
        /// variable is added while this method is being compiled.
        /// </summary>
        /// <param name="variable">The local variable.</param>
        public void AddLocalVariable(Evaluation variable)
        {
            localVariables.Add(variable);
        }

        /// <summary>
        /// Checks that the method is not inside another block, puts it on the block stack,
        /// reads the line ("int testMethod int one, int two"), adds the method to the program,
        /// declares the global variable for its result and declares its parameters as local variables.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if the method is inside an if, loop or another method, or the name is already used by a method.</exception>
        /// <exception cref="CommandException">Thrown if the line is not in the right form.</exception>
        /// <exception cref="VarException">Thrown if the method's name is already a variable, or a parameter name is not allowed or is used twice.</exception>
        protected override void LinkBlock()
        {
            ConditionalCommand? open = Program.PeekBlock();
            if (open != null)
            {
                throw new StoredProgramException($"A method cannot be declared inside the {open.BlockType} on line {open.OpeningLine}");
            }

            Program.Push(this);

            Match match = HeaderPattern.Match(parameterList);
            if (!match.Success)
            {
                throw new CommandException("method must be written like: method int name int a, int b");
            }

            Type = ReadType(match.Groups["type"].Value);
            MethodName = match.Groups["name"].Value;
            CheckVariableName(MethodName);
            Program.AddMethod(this);
            DeclareReturnVariable();

            Program.BeginMethodScope(this);
            if (match.Groups["params"].Success)
            {
                DeclareParameters(match.Groups["params"].Value);
            }
        }

        /// <summary>
        /// Nothing more to check: the whole line was checked in <see cref="LinkBlock"/>.
        /// </summary>
        /// <param name="parameter">Not used.</param>
        public override void CheckParameters(string[] parameter)
        {
        }

        /// <summary>
        /// At compile time, "end method" closes the method: after it, new variables are global again.
        /// </summary>
        /// <param name="closer">The "end method" command.</param>
        public override void Close(ConditionalCommand closer)
        {
            base.Close(closer);
            Program.EndMethodScope();
        }

        /// <summary>
        /// Reached when the program runs into the method's declaration: skips the method's
        /// lines, because they only run when the method is called.
        /// </summary>
        public override void Execute()
        {
            JumpPastEnd();
        }

        /// <summary>
        /// Reached at run time when the method's "end method" is reached: removes the call's
        /// frame, puts the local variables back to the values they had before the call, and goes
        /// back to the line after the call.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown if no method call is running.</exception>
        public override void EndReached()
        {
            CallFrame frame = Program.PopCall();
            frame.RestoreValues();
            Program.PC = frame.ReturnPC;
        }

        /// <summary>
        /// Checks that a type is int or real.
        /// </summary>
        /// <param name="type">The type as written.</param>
        /// <returns>The type in lower case.</returns>
        /// <exception cref="CommandException">Thrown if the type is not int or real.</exception>
        private static string ReadType(string type)
        {
            string lower = type.ToLowerInvariant();
            if (lower != "int" && lower != "real")
            {
                throw new CommandException($"The type must be int or real, not \"{type}\"");
            }

            return lower;
        }

        /// <summary>
        /// Declares the global variable that holds the method's result. It is declared before
        /// the method's scope starts, so it is global and can be used after the call.
        /// </summary>
        /// <exception cref="VarException">Thrown if a variable with the method's name already exists.</exception>
        private void DeclareReturnVariable()
        {
            if (Program.VariableDeclaredInScope(MethodName))
            {
                throw new VarException($"\"{MethodName}\" is already a variable, so it cannot also be a method name");
            }

            Evaluation result = Type == "int" ? new Int() : new Real();
            result.VarName = MethodName;
            result.LineNumber = LineNumber;
            result.Set(Program, MethodName);
            Program.AddVariable(result);
            ReturnVariable = result;
        }

        /// <summary>
        /// Declares each parameter ("int one, int two") as a local variable of this method.
        /// </summary>
        /// <param name="text">The parameter list.</param>
        /// <exception cref="CommandException">Thrown if a parameter is not written as "type name".</exception>
        /// <exception cref="VarException">Thrown if a name is not allowed or is used twice.</exception>
        private void DeclareParameters(string text)
        {
            foreach (string item in text.Split(','))
            {
                string[] parts = item.Trim().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2)
                {
                    throw new CommandException($"Each parameter must be written as a type and a name, e.g. int one, not \"{item.Trim()}\"");
                }

                string type = ReadType(parts[0]);
                string name = parts[1];
                CheckVariableName(name);
                if (Program.VariableDeclaredInScope(name))
                {
                    throw new VarException($"The parameter \"{name}\" is used twice");
                }

                Evaluation parameter = type == "int" ? new Int() : new Real();
                parameter.VarName = name;
                parameter.LineNumber = LineNumber;
                parameter.Set(Program, name);
                Program.AddVariable(parameter);
                parameterVariables.Add(parameter);
            }
        }
    }
}
