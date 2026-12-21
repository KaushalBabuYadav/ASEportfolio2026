namespace BOOSE.Commands
{
    /// <summary>
    /// Base class for canvas commands with three whole-number parameters (e.g. pen r,g,b).
    /// </summary>
    public abstract class CommandThreeParameters : CommandTwoParameters
    {
        /// <summary>The third parameter's value, worked out when the command runs.</summary>
        protected int param3;

        /// <summary>The third parameter as written in the program.</summary>
        protected string param3unprocessed = string.Empty;

        /// <summary>How many parameters this command needs.</summary>
        protected override int ParameterCount => 3;

        /// <summary>
        /// Checks the parameters (see <see cref="CommandOneParameter.CheckParameters"/>)
        /// and stores the third one.
        /// </summary>
        /// <param name="parameterList">The parameters after splitting.</param>
        public override void CheckParameters(string[] parameterList)
        {
            base.CheckParameters(parameterList);
            param3unprocessed = parameterList[2];
        }

        /// <summary>
        /// Works out the values of all three parameters.
        /// </summary>
        public override void Execute()
        {
            base.Execute();
            param3 = EvaluateInteger(param3unprocessed);
        }
    }
}
