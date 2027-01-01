using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="ProgramRunner"/>, the facade used by the desktop app and the web version.
    /// </summary>
    [TestClass]
    public sealed class ProgramRunnerTests
    {
        /// <summary>
        /// A correct program runs, and the result has the drawing and a success message.
        /// </summary>
        [TestMethod]
        public void Run_CorrectProgram_Succeeds()
        {
            RunResult result = new ProgramRunner().Run("moveto 100,100\ncircle 50");

            Assert.IsTrue(result.Succeeded);
            Assert.IsFalse(result.HasSyntaxErrors);
            Assert.AreEqual(2, result.CommandCount);
            Assert.HasCount(1, result.Canvas.Shapes);
            Assert.AreEqual("Program ran successfully: 2 commands, 1 shapes drawn.", result.Message);
        }

        /// <summary>
        /// A program with syntax errors is not run; every error is returned and the canvas is empty.
        /// </summary>
        [TestMethod]
        public void Run_SyntaxErrors_AreAllReturned_AndNothingRuns()
        {
            RunResult result = new ProgramRunner().Run("circle 10\nmoveto 1\nbanana\ncircle 20");

            Assert.IsFalse(result.Succeeded);
            Assert.IsTrue(result.HasSyntaxErrors);
            Assert.HasCount(2, result.SyntaxErrors);
            Assert.StartsWith("Line 2", result.SyntaxErrors[0]);
            Assert.StartsWith("Line 3", result.SyntaxErrors[1]);
            Assert.StartsWith("Syntax errors (2) - the program was not run:", result.Message);
            Assert.IsEmpty(result.Canvas.Shapes);
        }

        /// <summary>
        /// A run-time error stops the program, and whatever was drawn before it is kept.
        /// </summary>
        [TestMethod]
        public void Run_RuntimeError_KeepsPartialDrawing()
        {
            RunResult result = new ProgramRunner().Run("circle 10\nint r = 0\ncircle r\ncircle 30");

            Assert.IsFalse(result.Succeeded);
            Assert.IsFalse(result.HasSyntaxErrors);
            Assert.StartsWith("Runtime error on line 3", result.Message);
            Assert.HasCount(1, result.Canvas.Shapes);
            Assert.AreEqual(10, ((CircleShape)result.Canvas.Shapes[0]).Radius);
        }

        /// <summary>
        /// An empty program (or null) runs and draws nothing.
        /// </summary>
        [TestMethod]
        public void Run_EmptyProgram_Succeeds()
        {
            RunResult empty = new ProgramRunner().Run(string.Empty);
            RunResult nothing = new ProgramRunner().Run(null!);

            Assert.IsTrue(empty.Succeeded);
            Assert.IsTrue(nothing.Succeeded);
            Assert.AreEqual(0, empty.CommandCount);
        }

        /// <summary>
        /// The result of a run can be turned straight into an SVG image for the web version.
        /// </summary>
        [TestMethod]
        public void Run_ThenRenderSvg_ContainsTheDrawing()
        {
            RunResult result = new ProgramRunner().Run("pen 0,255,0\nmoveto 50,60\ncircle 25");

            string svg = SvgRenderer.Render(result.Canvas);

            Assert.Contains("<circle cx=\"50\" cy=\"60\" r=\"25\" fill=\"none\" stroke=\"rgb(0,255,0)\"", svg);
        }
    }
}
