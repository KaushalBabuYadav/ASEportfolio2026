using BOOSE.Exceptions;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// What happened when a program was run by <see cref="ProgramRunner"/>.
    /// </summary>
    /// <param name="Succeeded">True if the program compiled and ran to the end.</param>
    /// <param name="Message">A one-line summary (or the run-time error) to show to the user.</param>
    /// <param name="SyntaxErrors">Every syntax error ("Line N: …"); empty if the program compiled.</param>
    /// <param name="Canvas">The canvas with whatever was drawn (up to a run-time error, if there was one).</param>
    /// <param name="CommandCount">The number of commands in the compiled program.</param>
    public sealed record RunResult(bool Succeeded, string Message, IReadOnlyList<string> SyntaxErrors, Canvas Canvas, int CommandCount)
    {
        /// <summary>True if the program had syntax errors, so it was not run at all.</summary>
        public bool HasSyntaxErrors => SyntaxErrors.Count > 0;
    }

    /// <summary>
    /// Facade pattern: compiles and runs a BOOSE program in one call, so every front end (the
    /// desktop app, the web version and the tests) handles programs in exactly the same way.
    /// It builds the <see cref="Canvas"/>, <see cref="StoredProgram"/>, <see cref="CommandFactory"/>
    /// and <see cref="Parser"/>, and turns their exceptions into a <see cref="RunResult"/>.
    /// </summary>
    public sealed class ProgramRunner
    {
        /// <summary>
        /// Compiles the program. If there are syntax errors, they are all returned and nothing runs.
        /// Otherwise the program runs; a run-time error stops it and is returned with whatever was
        /// drawn before it.
        /// </summary>
        /// <param name="programText">The BOOSE program.</param>
        /// <returns>The result, including the canvas.</returns>
        public RunResult Run(string programText)
        {
            var canvas = new Canvas();
            var program = new StoredProgram(canvas);
            var parser = new Parser(new CommandFactory(), program);

            try
            {
                parser.ParseProgram(programText ?? string.Empty);
            }
            catch (ParserException ex)
            {
                string message = $"Syntax errors ({parser.Errors.Count}) - the program was not run:\n{ex.Message}";
                return new RunResult(false, message, parser.Errors.ToList(), new Canvas(), program.Count);
            }

            try
            {
                program.Run();
                string message = $"Program ran successfully: {program.Count} commands, {canvas.Shapes.Count} shapes drawn.";
                return new RunResult(true, message, System.Array.Empty<string>(), canvas, program.Count);
            }
            catch (BOOSEException ex)
            {
                return new RunResult(false, ex.Message, System.Array.Empty<string>(), canvas, program.Count);
            }
            catch (Exception ex)
            {
                return new RunResult(false, $"Unexpected error: {ex.Message}", System.Array.Empty<string>(), canvas, program.Count);
            }
        }
    }
}
