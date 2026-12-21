using System.Globalization;
using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// write text – writes text at the pen position, in the pen colour.
    /// Everything after the command word is one parameter, so commas are kept.
    /// Text in double quotes is written without the quotes; a number is written as it is.
    /// (Writing the result of expressions such as write "£" + y is added in Feature 2.)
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
                ? Array.Empty<string>()
                : new[] { ParameterList.Trim() };
            return parameters.Length;
        }

        /// <summary>
        /// Checks there is something to write.
        /// </summary>
        /// <param name="parameter">The parameter list as one item.</param>
        /// <exception cref="CommandException">Thrown if there is nothing after "write".</exception>
        public override void CheckParameters(string[] parameter)
        {
            if (parameter.Length != 1)
            {
                throw new CommandException($"Invalid number of parameters in {Name}, should have something to write");
            }
        }

        /// <summary>
        /// Works out the text and writes it on the canvas.
        /// </summary>
        public override void Execute()
        {
            Canvas.WriteText(EvaluateText(parameters[0]));
        }

        /// <summary>
        /// Turns the parameter into the text to show: quoted text loses its quotes,
        /// a number stays as it is, and anything else is worked out by the program
        /// (in Feature 1 that is a variable name).
        /// </summary>
        /// <param name="text">The parameter as written in the program.</param>
        /// <returns>The text to write.</returns>
        /// <exception cref="StoredProgramException">Thrown if it cannot be worked out.</exception>
        protected virtual string EvaluateText(string text)
        {
            if (text.Length >= 2 && text.StartsWith('"') && text.EndsWith('"'))
            {
                return text.Substring(1, text.Length - 2);
            }

            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            {
                return text;
            }

            return Program.EvaluateExpression(text);
        }
    }
}
