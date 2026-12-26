using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Commands
{
    /// <summary>
    /// array int name size or array real name size – declares an array with a fixed number
    /// of slots, numbered from 0, e.g. array int nums 10 has slots 0 to 9. Every slot starts at 0.
    /// Slots are read with peek and written with poke (<see cref="Peek"/> and <see cref="Poke"/>
    /// extend this class, as in Dr Mullier's class design).
    /// </summary>
    public class Array : Evaluation
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Array()
        {
        }

        /// <summary>True for an array of reals, false for an array of ints.</summary>
        public bool IsReal { get; private set; }

        /// <summary>The size as written in the program, e.g. "10".</summary>
        public string SizeExpression { get; private set; } = string.Empty;

        /// <summary>
        /// Keeps everything after the command word as one parameter.
        /// </summary>
        /// <param name="ParameterList">The text after the command word.</param>
        /// <returns>1 if there is any text, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList) ? System.Array.Empty<string>() : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks "int|real name size" and adds the array to the program at compile time.
        /// </summary>
        /// <param name="parameter">The text after "array" as one item.</param>
        /// <exception cref="CommandException">Thrown if a part is missing or the type is not int or real.</exception>
        /// <exception cref="VarException">Thrown if the name is not allowed or already declared.</exception>
        public override void CheckParameters(string[] parameter)
        {
            string[] parts = (parameter.Length == 0 ? string.Empty : parameter[0])
                .Split((char[]?)null, 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 3)
            {
                throw new CommandException($"{Name} needs a type, a name and a size, e.g. {Name} int nums 10");
            }

            string type = parts[0].ToLowerInvariant();
            if (type != "int" && type != "real")
            {
                throw new CommandException($"The array type must be int or real, not \"{parts[0]}\"");
            }

            CheckVariableName(parts[1]);
            if (Program.VariableDeclaredInScope(parts[1]))
            {
                throw new VarException($"Variable \"{parts[1]}\" has already been declared");
            }

            Program.ValidateExpression(parts[2]);

            IsReal = type == "real";
            VarName = parts[1];
            SizeExpression = parts[2];
            Program.AddVariable(this);
        }

        /// <summary>
        /// Creates the array with every slot set to 0.
        /// </summary>
        /// <exception cref="VarException">Thrown if the size is less than 1.</exception>
        public override void Execute()
        {
            int size = EvaluateInteger(SizeExpression);
            if (size < 1)
            {
                throw new VarException($"The size of array \"{VarName}\" must be at least 1, not {size}");
            }

            Value = IsReal ? new double[size] : (object)new int[size];
        }

        /// <summary>
        /// An array cannot be used directly in an expression; peek must be used to read a slot.
        /// </summary>
        /// <returns>Never returns.</returns>
        /// <exception cref="VarException">Always thrown.</exception>
        public override BooseValue GetValue()
        {
            throw new VarException($"\"{VarName}\" is an array: use peek to read one of its slots");
        }

        /// <summary>
        /// Reads one slot.
        /// </summary>
        /// <param name="index">The slot number, from 0.</param>
        /// <returns>The value in the slot.</returns>
        /// <exception cref="VarException">Thrown if the index is outside the array or the array has not been created.</exception>
        public BooseValue GetElement(int index)
        {
            CheckIndex(index);
            return Value is double[] reals ? BooseValue.FromReal(reals[index]) : BooseValue.FromInt(((int[])Value)[index]);
        }

        /// <summary>
        /// Writes one slot. A real stored in an int array is cut down to its whole part.
        /// </summary>
        /// <param name="index">The slot number, from 0.</param>
        /// <param name="value">The value to store.</param>
        /// <exception cref="VarException">Thrown if the index is outside the array or the array has not been created.</exception>
        /// <exception cref="ExpressionException">Thrown if the value is not a number.</exception>
        public void SetElement(int index, BooseValue value)
        {
            CheckIndex(index);
            if (Value is double[] reals)
            {
                reals[index] = value.AsReal();
            }
            else
            {
                ((int[])Value)[index] = value.AsInt();
            }
        }

        /// <summary>
        /// Finds the array with the given name, for peek and poke.
        /// </summary>
        /// <param name="arrayName">The array's name.</param>
        /// <returns>The array.</returns>
        /// <exception cref="VarException">Thrown if there is no variable with that name or it is not an array.</exception>
        protected Array FindArray(string arrayName)
        {
            if (Program.GetVariable(arrayName) is not Array array)
            {
                throw new VarException($"\"{arrayName}\" is not an array");
            }

            return array;
        }

        /// <summary>
        /// Splits "nums 5" into the array name and the index expression, and checks both at compile time.
        /// </summary>
        /// <param name="text">The text, e.g. "nums i + 1".</param>
        /// <returns>The array name and the index expression.</returns>
        /// <exception cref="CommandException">Thrown if the index is missing.</exception>
        /// <exception cref="VarException">Thrown if the array has not been declared or is not an array.</exception>
        protected (string ArrayName, string Index) CheckArrayAndIndex(string text)
        {
            string[] parts = text.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2)
            {
                throw new CommandException($"{Name} needs an array name and an index, e.g. nums 5");
            }

            if (!Program.VariableExists(parts[0]))
            {
                throw new VarException($"Array \"{parts[0]}\" has not been declared");
            }

            FindArray(parts[0]);
            Program.ValidateExpression(parts[1]);
            return (parts[0], parts[1]);
        }

        private void CheckIndex(int index)
        {
            int length = Value switch
            {
                int[] ints => ints.Length,
                double[] reals => reals.Length,
                _ => throw new VarException($"Array \"{VarName}\" has not been created yet")
            };

            if (index < 0 || index >= length)
            {
                throw new VarException($"Index {index} is outside array \"{VarName}\" (0 to {length - 1})");
            }
        }
    }
}
