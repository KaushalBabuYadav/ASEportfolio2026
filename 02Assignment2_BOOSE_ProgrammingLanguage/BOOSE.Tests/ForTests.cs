using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for for and end for.
    /// </summary>
    [TestClass]
    public sealed class ForTests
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
        /// A for counts from the first value to the last value (both included) in steps.
        /// </summary>
        [TestMethod]
        public void For_CountsUpInSteps()
        {
            Assert.AreEqual("1,4,7,10", Radii(TestHelper.Run("for i = 1 to 10 step 3\ncircle i\nend for")));
        }

        /// <summary>
        /// Without a step, a for counts up in ones.
        /// </summary>
        [TestMethod]
        public void For_WithoutStep_CountsInOnes()
        {
            Assert.AreEqual("1,2,3,4", Radii(TestHelper.Run("for i = 1 to 4\ncircle i\nend for")));
        }

        /// <summary>
        /// A negative step counts down.
        /// </summary>
        [TestMethod]
        public void For_NegativeStep_CountsDown()
        {
            Assert.AreEqual("9,6,3", Radii(TestHelper.Run("for i = 9 to 1 step -3\ncircle i\nend for")));
        }

        /// <summary>
        /// When the first value is already past the last value, the loop runs zero times.
        /// </summary>
        [TestMethod]
        public void For_StartPastEnd_RunsZeroTimes()
        {
            Assert.AreEqual("99", Radii(TestHelper.Run("for i = 5 to 1\ncircle i\nend for\ncircle 99")));
        }

        /// <summary>
        /// The first value, last value and step can be expressions using variables.
        /// </summary>
        [TestMethod]
        public void For_BoundsCanBeExpressions()
        {
            Assert.AreEqual("10,15,20", Radii(TestHelper.Run("int low = 5\nint size = 5\nfor r = low * 2 to low * 4 step size\ncircle r\nend for")));
        }

        /// <summary>
        /// The for declares its loop variable as an int, and a second for can use it again.
        /// </summary>
        [TestMethod]
        public void For_DeclaresLoopVariable_AndItCanBeReused()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram("for n = 1 to 2\ncircle n\nend for\nfor n = 3 to 4\ncircle n\nend for");
            program.Run();

            Assert.IsInstanceOfType<Int>(program.GetVariable("n"));
            Assert.AreEqual("1,2,3,4", Radii((Canvas)program.Canvas));
        }

        /// <summary>
        /// An int that was already declared can be the loop variable.
        /// </summary>
        [TestMethod]
        public void For_ExistingIntVariable_IsUsed()
        {
            Assert.AreEqual("2,4", Radii(TestHelper.Run("int k = 100\nfor k = 2 to 4 step 2\ncircle k\nend for")));
        }

        /// <summary>
        /// Loops can be nested, and an if can be inside a for.
        /// </summary>
        [TestMethod]
        public void NestedFors_WithIf_RunTheRightLines()
        {
            Canvas canvas = TestHelper.Run(
                "for i = 1 to 3\n" +
                "  for j = 1 to 2\n" +
                "    if i != 2\ncircle i * 10 + j\nend if\n" +
                "  end for\n" +
                "end for");

            Assert.AreEqual("11,12,31,32", Radii(canvas));
        }

        /// <summary>
        /// A real variable cannot be the loop variable.
        /// </summary>
        [TestMethod]
        public void For_RealLoopVariable_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("real x\nfor x = 1 to 3\ncircle 5\nend for"));

            Assert.Contains("Line 2: The loop variable \"x\" must be an int", e.Message);
        }

        /// <summary>
        /// A for line written the wrong way is a syntax error.
        /// </summary>
        [TestMethod]
        public void For_WrongForm_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("for i = 1 until 3\ncircle 5\nend for"));

            Assert.Contains("Line 1: for must be written like: for count = 1 to 10 step 2", e.Message);
        }

        /// <summary>
        /// A step of 0 would never finish, so it is a run-time error.
        /// </summary>
        [TestMethod]
        public void For_StepZero_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("int s = 0\nfor i = 1 to 3 step s\ncircle 5\nend for"));

            Assert.Contains("Runtime error on line 2", e.Message);
            Assert.Contains("cannot be 0", e.Message);
        }

        /// <summary>
        /// A for with no end for is a syntax error, and end if cannot close a for.
        /// </summary>
        [TestMethod]
        public void For_BadlyMatched_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("for i = 1 to 3\ncircle i"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("for i = 1 to 3\ncircle i\nend if\nend for"));

            Assert.Contains("Line 1: This for has no \"end for\"", e1.Message);
            Assert.Contains("Line 3: \"end if\" does not match the for on line 1", e2.Message);
        }
    }
}
