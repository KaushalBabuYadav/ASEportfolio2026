using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// write expression – writes the result of an expression at the pen position, in the pen colour,
    /// e.g. write 42, write "Hello", write length * width, write "£" + y.
    /// Everything after the command word is one expression, so commas inside text are kept.
    /// </summary>
    public class Write : CanvasCommand
    {
        /// <summary>
        /// Blank constructor for the <see cref="BOOSEarchitecture.CommandFactory"/>.
        /// </summary>
        public Write()
        {
        }

        /// <summary>
        /// Keeps the whole parameter list as one parameter instead of splitting it at the commas.
        /// </summary>
        /// <param name="ParameterList">The text after "write".</param>
        /// <returns>1 if there is something to write, otherwise 0.</returns>
        public override int ProcessParameters(string ParameterList)
        {
            parameters = string.IsNullOrWhiteSpace(ParameterList)
                ? System.Array.Empty<string>()
                : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks there is something to write and that it is a correctly written expression
        /// whose variables have been declared.
        /// </summary>
        /// <param name="parameter">The parameter list as one item.</param>
        /// <exception cref="CommandException">Thrown if there is nothing after "write".</exception>
        public override void CheckParameters(string[] parameter)
        {
            if (parameter.Length != 1)
            {
                throw new CommandException($"Invalid number of parameters in {Name}, should have something to write");
            }

            Program.ValidateExpression(parameter[0]);
        }

        /// <summary>
        /// Works out the text and writes it on the canvas.
        /// </summary>
        public override void Execute()
        {
            Canvas.WriteText(EvaluateText(parameters[0]));
        }

        /// <summary>
        /// Works out the expression and returns it as text (reals always show a decimal point).
        /// </summary>
        /// <param name="text">The expression as written in the program.</param>
        /// <returns>The text to write.</returns>
        /// <exception cref="StoredProgramException">Thrown if it cannot be worked out.</exception>
        protected virtual string EvaluateText(string text)
        {
            return Program.EvaluateExpression(text);
        }
    }
}
