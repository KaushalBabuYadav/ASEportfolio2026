using System.Collections;
using System.Globalization;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Expressions;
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
        private readonly Dictionary<string, ExpressionNode> parsedExpressions = new Dictionary<string, ExpressionNode>();
        private readonly Stack<ConditionalCommand> blocks = new Stack<ConditionalCommand>();
        private readonly Dictionary<string, Method> methods = new Dictionary<string, Method>();
        private Method? compilingMethod;
        private readonly Stack<CallFrame> callFrames = new Stack<CallFrame>();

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

        /// <summary>
        /// The most commands <see cref="Run"/> will carry out before it stops the program,
        /// so a loop that never ends cannot freeze the app. 100,000 by default.
        /// </summary>
        public int MaxSteps { get; set; } = 100_000;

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
        /// The method whose lines are being compiled or run, or null outside any method.
        /// Variables declared while it is set are local to that method.
        /// </summary>
        public virtual Method? CurrentMethod => callFrames.Count > 0 ? callFrames.Peek().Method : compilingMethod;

        /// <summary>
        /// The most method calls that can be running at once (calls inside calls). A method
        /// that calls itself forever is stopped with a run-time error when it reaches this. 1000 by default.
        /// </summary>
        public int MaxCallDepth { get; set; } = 1000;

        /// <summary>
        /// The number of method calls that have not returned yet (0 outside any method).
        /// </summary>
        public int CallDepth => callFrames.Count;

        /// <summary>
        /// Called at run time by a <see cref="Call"/>: remembers which method is running and
        /// where to go back to. While the frame is on the stack, variable names are looked up
        /// in that method's local variables first.
        /// </summary>
        /// <param name="frame">The method being called and the program counter to return to.</param>
        public virtual void PushCall(CallFrame frame)
        {
            callFrames.Push(frame);
        }

        /// <summary>
        /// Called at run time when a method reaches "end method": removes its frame.
        /// </summary>
        /// <returns>The frame, which holds the program counter to return to.</returns>
        /// <exception cref="StoredProgramException">Thrown if no method is running.</exception>
        public virtual CallFrame PopCall()
        {
            if (callFrames.Count == 0)
            {
                throw new StoredProgramException("end method was reached but no method was called");
            }

            return callFrames.Pop();
        }

        /// <summary>
        /// Adds (or replaces) a variable. Inside a method the variable is local: it is stored
        /// under "methodName.variableName", so it does not clash with a global variable or with
        /// a variable of another method, and the method records it in its local variables.
        /// </summary>
        /// <param name="Variable">The variable to add.</param>
        public virtual void AddVariable(Evaluation Variable)
        {
            Method? method = CurrentMethod;
            if (method == null)
            {
                variables[Variable.VarName] = Variable;
                return;
            }

            variables[LocalKey(method, Variable.VarName)] = Variable;
            method.AddLocalVariable(Variable);
        }

        /// <summary>
        /// Returns true if a variable with this name can be used here: a local variable of the
        /// current method, or a global variable.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool VariableExists(string varName)
        {
            return FindVariable(varName.Trim()) != null;
        }

        /// <summary>
        /// Returns true if a variable with this name has been declared in the current scope
        /// only (inside the current method, or globally outside methods). Used to stop the
        /// same name being declared twice, while still letting a method have a local variable
        /// with the same name as a global one.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>True if it is already declared in this scope.</returns>
        public virtual bool VariableDeclaredInScope(string varName)
        {
            Method? method = CurrentMethod;
            string name = varName.Trim();
            return variables.ContainsKey(method == null ? name : LocalKey(method, name));
        }

        /// <summary>
        /// Returns the variable (the Int, Real or array command that declared it) with this name.
        /// A local variable of the current method is found before a global one.
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>The variable.</returns>
        /// <exception cref="VarException">Thrown if the variable does not exist.</exception>
        public virtual Evaluation GetVariable(string varName)
        {
            return FindVariable(varName.Trim()) ?? throw new VarException($"Variable \"{varName.Trim()}\" does not exist");
        }

        private Evaluation? FindVariable(string name)
        {
            Method? method = CurrentMethod;
            if (method != null && variables.TryGetValue(LocalKey(method, name), out Evaluation? local))
            {
                return local;
            }

            return variables.TryGetValue(name, out Evaluation? global) ? global : null;
        }

        private static string LocalKey(Method method, string name) => method.MethodName + "." + name;

        /// <summary>
        /// Adds a method to the program's table of methods so a call can find it.
        /// </summary>
        /// <param name="M">The method.</param>
        /// <exception cref="StoredProgramException">Thrown if a method with this name already exists.</exception>
        public virtual void AddMethod(Method M)
        {
            if (methods.ContainsKey(M.MethodName))
            {
                throw new StoredProgramException($"A method called \"{M.MethodName}\" has already been declared");
            }

            methods[M.MethodName] = M;
        }

        /// <summary>
        /// Returns true if a method with this name has been declared.
        /// </summary>
        /// <param name="methodName">The method's name.</param>
        /// <returns>True if it exists.</returns>
        public virtual bool MethodExists(string methodName)
        {
            return methods.ContainsKey(methodName.Trim());
        }

        /// <summary>
        /// Returns the method with this name.
        /// </summary>
        /// <param name="methodName">The method's name.</param>
        /// <returns>The method.</returns>
        /// <exception cref="StoredProgramException">Thrown if there is no such method.</exception>
        public virtual Method GetMethod(string methodName)
        {
            return methods.TryGetValue(methodName.Trim(), out Method? method)
                ? method
                : throw new StoredProgramException($"There is no method called \"{methodName.Trim()}\"");
        }

        /// <summary>
        /// Called at compile time when a method starts: until <see cref="EndMethodScope"/> is
        /// called, new variables are local to this method.
        /// </summary>
        /// <param name="method">The method being compiled.</param>
        public virtual void BeginMethodScope(Method method)
        {
            compilingMethod = method;
        }

        /// <summary>
        /// Called at compile time by "end method": variables are global again.
        /// </summary>
        public virtual void EndMethodScope()
        {
            compilingMethod = null;
        }

        /// <summary>
        /// Returns the value of a variable as a string, e.g. "50" or "155.0".
        /// </summary>
        /// <param name="varName">Name of the variable.</param>
        /// <returns>Its value as text.</returns>
        /// <exception cref="StoredProgramException">Thrown if the variable does not exist, as IStoredProgram requires.</exception>
        public virtual string GetVarValue(string varName)
        {
            if (!VariableExists(varName))
            {
                throw new StoredProgramException($"Variable \"{varName.Trim()}\" does not exist");
            }

            return GetVariable(varName).GetValue().ToString();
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
        /// Works out an expression and returns the result as text, e.g. "2 * radius" gives "100".
        /// </summary>
        /// <param name="Exp">The expression.</param>
        /// <returns>The result as text.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual string EvaluateExpression(string Exp)
        {
            return Evaluate(Exp).ToString();
        }

        /// <summary>
        /// Works out an expression and returns the typed result (int, real, text or true/false).
        /// Each expression is parsed once and the tree is kept, so loops do not parse it again.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is wrong or cannot be worked out.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that does not exist.</exception>
        public virtual BooseValue Evaluate(string expression)
        {
            return GetParsed(expression).Evaluate(name => GetVariable(name).GetValue());
        }

        /// <summary>
        /// Checks an expression at compile time: it must be correctly written and every
        /// variable it uses must already have been declared. Nothing is worked out.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <exception cref="ExpressionException">Thrown if the expression is badly written.</exception>
        /// <exception cref="VarException">Thrown if it uses a variable that has not been declared.</exception>
        public virtual void ValidateExpression(string expression)
        {
            var names = new List<string>();
            GetParsed(expression).CollectVariables(names);
            foreach (string name in names)
            {
                if (!VariableExists(name))
                {
                    throw new VarException($"Variable \"{name}\" has not been declared");
                }
            }
        }

        private ExpressionNode GetParsed(string expression)
        {
            string key = (expression ?? string.Empty).Trim();
            if (!parsedExpressions.TryGetValue(key, out ExpressionNode? node))
            {
                node = ExpressionParser.Parse(key);
                parsedExpressions[key] = node;
            }

            return node;
        }

        /// <summary>
        /// Pushes a block command (if, else, while or for) onto the block stack at compile
        /// time, so the "end" that closes it can find it.
        /// </summary>
        /// <param name="Com">The block command.</param>
        public virtual void Push(ConditionalCommand Com)
        {
            blocks.Push(Com);
        }

        /// <summary>
        /// Takes the innermost open block off the block stack.
        /// </summary>
        /// <returns>The block command.</returns>
        /// <exception cref="StoredProgramException">Thrown if there is no open block, i.e. an end without an if, while or for.</exception>
        public virtual ConditionalCommand Pop()
        {
            if (blocks.Count == 0)
            {
                throw new StoredProgramException("There is no if, while or for to end");
            }

            return blocks.Pop();
        }

        /// <summary>
        /// Returns the innermost open block without taking it off the stack.
        /// </summary>
        /// <returns>The block command, or null if no block is open.</returns>
        public virtual ConditionalCommand? PeekBlock()
        {
            return blocks.Count == 0 ? null : blocks.Peek();
        }

        /// <summary>
        /// The blocks that have been opened but not ended, the first one opened first.
        /// The parser reports each one as a syntax error after the last line.
        /// </summary>
        public IReadOnlyList<ConditionalCommand> OpenBlocks => blocks.Reverse().ToList();

        /// <summary>
        /// Sets the program counter back to the first command and forgets any method calls.
        /// </summary>
        public virtual void ResetProgram()
        {
            PC = 0;
            callFrames.Clear();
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
        /// Runs the program from the first command to the end. Commands such as if and while
        /// can change the program counter to jump. If a command fails, the program stops and
        /// a <see cref="StoredProgramException"/> reports the line number and the problem
        /// (a run-time error). The program is also stopped after <see cref="MaxSteps"/>
        /// commands, because it probably has a loop that never ends.
        /// </summary>
        /// <exception cref="StoredProgramException">Thrown when a command fails at run time or the program runs too long.</exception>
        public virtual void Run()
        {
            ResetProgram();
            int steps = 0;
            while (Commandsleft())
            {
                Command command = commands[PC];
                steps++;
                if (steps > MaxSteps)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): the program was stopped after {MaxSteps} steps, it may have a loop that never ends");
                }

                PC++;
                try
                {
                    command.Execute();
                }
                catch (BOOSEException e)
                {
                    throw new StoredProgramException($"Runtime error on line {command.LineNumber} ({command}): {e.Message}");
                }
            }
        }

        /// <summary>
        /// Removes all commands, variables, methods and open blocks and resets the program counter.
        /// </summary>
        public virtual void Clear()
        {
            commands.Clear();
            variables.Clear();
            parsedExpressions.Clear();
            blocks.Clear();
            methods.Clear();
            compilingMethod = null;
            callFrames.Clear();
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
