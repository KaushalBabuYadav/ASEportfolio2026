using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSEWeb
{
    /// <summary>
    /// What the web page sends to <c>POST /api/run</c>: the BOOSE program to run.
    /// </summary>
    /// <param name="Program">The program text from the page's program box.</param>
    public sealed record RunRequest(string? Program);

    /// <summary>
    /// What <c>POST /api/run</c> sends back to the web page (as JSON).
    /// </summary>
    /// <param name="Succeeded">True if the program compiled and ran to the end.</param>
    /// <param name="Message">The same message the desktop app shows.</param>
    /// <param name="SyntaxErrors">Every syntax error, or an empty list.</param>
    /// <param name="Svg">The drawing as an SVG image, ready to put in the page.</param>
    /// <param name="CommandCount">The number of commands in the compiled program.</param>
    public sealed record RunResponse(bool Succeeded, string Message, IReadOnlyList<string> SyntaxErrors, string Svg, int CommandCount)
    {
        /// <summary>
        /// Turns the library's <see cref="RunResult"/> into a response, drawing the canvas as SVG.
        /// </summary>
        /// <param name="result">The result from <see cref="ProgramRunner"/>.</param>
        /// <returns>The response for the page.</returns>
        public static RunResponse From(RunResult result)
        {
            return new RunResponse(result.Succeeded, result.Message, result.SyntaxErrors, SvgRenderer.Render(result.Canvas), result.CommandCount);
        }
    }

    /// <summary>
    /// Settings for the web version.
    /// </summary>
    public static class WebSettings
    {
        /// <summary>The address the web version runs on (only on this computer).</summary>
        public const string Url = "http://localhost:5080";

        /// <summary>The longest program (in characters) the server will run, so a huge request cannot overload it.</summary>
        public const int MaxProgramLength = 100_000;
    }
}
