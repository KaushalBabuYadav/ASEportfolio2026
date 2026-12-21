using BOOSE.Exceptions;

namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for canvas commands with one whole-number parameter (e.g. circle r).
    /// <see cref="CommandTwoParameters"/> and <see cref="CommandThreeParameters"/> build on it,
    /// each adding one parameter (the Template Method pattern: the checking and evaluating
    /// steps are written once here and extended by the derived classes).
    /// </summary>
    public abstract class CommandOneParameter : CanvasCommand
    {
        /// <summary>The first parameter's value, worked out when the command runs.</summary>
        protected int param1;

        /// <summary>The first parameter as written in the program.</summary>
        protected string param1unprocessed = string.Empty;

        /// <summary>How many parameters this command needs.</summary>
        protected virtual int ParameterCount => 1;

        /// <summary>
        /// Checks there is the right number of parameters and that each one is a whole number.
        /// </summary>
        /// <param name="parameterList">The parameters after splitting.</param>
        /// <exception cref="CommandException">Thrown if the number of parameters is wrong or one is not a whole number.</exception>
        public override void CheckParameters(string[] parameterList)
        {
            if (parameterList.Length != ParameterCount)
            {
                string plural = ParameterCount == 1 ? string.Empty : "s";
                throw new CommandException($"Invalid number of parameters in {Name}, should have {ParameterCount} parameter{plural} but has {parameterList.Length}");
            }

            foreach (string parameter in parameterList)
            {
                CheckIntegerParameter(parameter);
            }

            param1unprocessed = parameterList[0];
        }

        /// <summary>
        /// Works out the value of the first parameter. Derived commands call
        /// base.Execute() first and then use <see cref="param1"/>.
        /// </summary>
        public override void Execute()
        {
            param1 = EvaluateInteger(param1unprocessed);
        }
    }
}
