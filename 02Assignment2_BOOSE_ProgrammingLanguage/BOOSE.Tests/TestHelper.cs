using BOOSE.BOOSEarchitecture;

namespace BOOSE.Tests
{
    /// <summary>
    /// Shared code for the unit tests: compiles and runs a BOOSE program the same way the app does.
    /// </summary>
    internal static class TestHelper
    {
        /// <summary>
        /// Parses and runs a BOOSE program on a new canvas.
        /// </summary>
        /// <param name="programText">The program, with lines separated by "\n".</param>
        /// <returns>The canvas after the program has run, to check the pen and the shapes.</returns>
        public static Canvas Run(string programText)
        {
            var canvas = new Canvas();
            var program = new StoredProgram(canvas);
            var parser = new Parser(new CommandFactory(), program);

            parser.ParseProgram(programText);
            program.Run();

            return canvas;
        }
    }
}
