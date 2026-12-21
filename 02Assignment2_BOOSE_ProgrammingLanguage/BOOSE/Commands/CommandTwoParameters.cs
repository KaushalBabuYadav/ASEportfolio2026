namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for canvas commands with two whole-number parameters (e.g. moveto x,y).
    /// </summary>
    public abstract class CommandTwoParameters : CommandOneParameter
    {
        /// <summary>The second parameter's value, worked out when the command runs.</summary>
        protected int param2;

        /// <summary>The second parameter as written in the program.</summary>
        protected string param2unprocessed = string.Empty;

        /// <summary>How many parameters this command needs.</summary>
        protected override int ParameterCount => 2;

        /// <summary>
        /// Checks the parameters (see <see cref="CommandOneParameter.CheckParameters"/>)
        /// and stores the second one.
        /// </summary>
        /// <param name="parameterList">The parameters after splitting.</param>
        public override void CheckParameters(string[] parameterList)
        {
            base.CheckParameters(parameterList);
            param2unprocessed = parameterList[1];
        }

        /// <summary>
        /// Works out the values of the first two parameters.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            param2 = EvaluateInteger(param2unprocessed);
        }
    }
}
