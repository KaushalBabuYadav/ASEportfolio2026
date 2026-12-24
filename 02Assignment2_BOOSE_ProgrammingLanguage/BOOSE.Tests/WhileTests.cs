using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for while and end while, and for the step limit that stops loops that never end.
    /// </summary>
    [TestClass]
    public sealed class WhileTests
    {
        /// <summary>
        /// Lists the radius of every circle drawn, e.g. "10,30".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <returns>The radii, separated by commas.</returns>
        private static string Radii(Canvas canvas)
        {
            return string.Join(",", canvas.Shapes.OfType<CircleShape>().Select(c => c.Radius));
        }

        /// <summary>
        /// The lines inside the while run until the condition is false.
        /// </summary>
        [TestMethod]
        public void While_RunsUntilConditionIsFalse()
        {
            Canvas canvas = TestHelper.Run("int r = 10\nwhile r <= 40\ncircle r\nr = r + 10\nend while\ncircle 99");

            Assert.AreEqual("10,20,30,40,99", Radii(canvas));
        }

        /// <summary>
        /// When the condition is false at the start, the lines inside never run.
        /// </summary>
        [TestMethod]
        public void While_FalseAtStart_RunsZeroTimes()
        {
            Canvas canvas = TestHelper.Run("int r = 50\nwhile r < 10\ncircle r\nr = r + 1\nend while\ncircle 99");

            Assert.AreEqual("99", Radii(canvas));
        }

        /// <summary>
        /// A while can be inside another while (3 x 2 = 6 circles).
        /// </summary>
        [TestMethod]
        public void NestedWhiles_RunInnerLoopEachTime()
        {
            Canvas canvas = TestHelper.Run(
                "int i = 1\nint j = 0\n" +
                "while i <= 3\n" +
                "  j = 1\n" +
                "  while j <= 2\ncircle i * 10 + j\nj = j + 1\nend while\n" +
                "  i = i + 1\n" +
                "end while");

            Assert.AreEqual("11,12,21,22,31,32", Radii(canvas));
        }

        /// <summary>
        /// A loop that never ends is stopped with a run-time error instead of freezing the app.
        /// </summary>
        [TestMethod]
        public void While_NeverEnding_IsStoppedByStepLimit()
        {
            var program = new StoredProgram(new Canvas()) { MaxSteps = 1000 };
            new Parser(new CommandFactory(), program).ParseProgram("int x = 0\nwhile x < 1\nx = 0\nend while");

            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => program.Run());

            Assert.Contains("stopped after 1000 steps", e.Message);
            Assert.Contains("loop that never ends", e.Message);
        }

        /// <summary>
        /// A while with no end while, and an end while with no while, are syntax errors.
        /// </summary>
        [TestMethod]
        public void While_BadlyMatched_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int x = 1\nwhile x < 5\nx = x + 1"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 10\nend while"));

            Assert.Contains("Line 2: This while has no \"end while\"", e1.Message);
            Assert.Contains("Line 2: \"end while\" has no matching while", e2.Message);
        }

        /// <summary>
        /// An if inside a while must be ended before the end while.
        /// </summary>
        [TestMethod]
        public void EndWhile_InsideOpenIf_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int x = 1\nwhile x < 5\nif x > 2\nx = x + 1\nend while\nend if"));

            Assert.Contains("Line 5: \"end while\" does not match the if on line 3", e.Message);
        }
    }
}
