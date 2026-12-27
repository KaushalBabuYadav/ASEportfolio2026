using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for call: running a method, passing values to its parameters and coming back.
    /// </summary>
    [TestClass]
    public sealed class CallTests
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
        /// A call runs the method's lines and then carries on with the line after the call.
        /// </summary>
        [TestMethod]
        public void Call_RunsMethodLines_ThenComesBack()
        {
            Canvas canvas = TestHelper.Run("method int drawTwo\ncircle 10\ncircle 20\nend method\ncircle 1\ncall drawTwo\ncircle 2");

            Assert.AreEqual("1,10,20,2", Radii(canvas));
        }

        /// <summary>
        /// A method can be called more than once.
        /// </summary>
        [TestMethod]
        public void Call_Twice_RunsMethodTwice()
        {
            Canvas canvas = TestHelper.Run("method int ring\ncircle 5\nend method\ncall ring\ncall ring");

            Assert.AreEqual("5,5", Radii(canvas));
        }

        /// <summary>
        /// The values after the method name are given to its parameters.
        /// </summary>
        [TestMethod]
        public void Call_PassesValuesToParameters()
        {
            Canvas canvas = TestHelper.Run("method int ring int r\ncircle r\nend method\ncall ring 5\ncall ring 7");

            Assert.AreEqual("5,7", Radii(canvas));
        }

        /// <summary>
        /// The values can be expressions using the caller's variables, separated by spaces or by commas.
        /// </summary>
        [TestMethod]
        public void Call_ValuesCanBeExpressions_SeparatedBySpacesOrCommas()
        {
            Canvas canvas = TestHelper.Run(
                "int a = 3\nmethod int m int x, int y\ncircle x * 10 + y\nend method\n" +
                "call m a 4\ncall m 1, a + 2");

            Assert.AreEqual("34,15", Radii(canvas));
        }

        /// <summary>
        /// A real parameter keeps the decimal part; an int parameter cuts it off.
        /// </summary>
        [TestMethod]
        public void Call_RealAndIntParameters_ConvertValues()
        {
            Canvas canvas = TestHelper.Run("method int show real r, int n\nwrite r\nwrite n\nend method\ncall show 2.5, 7.9");

            Assert.AreEqual("2.5|7", string.Join("|", canvas.Shapes.OfType<TextShape>().Select(t => t.Text)));
        }

        /// <summary>
        /// A parameter with the same name as a global variable does not change the global variable.
        /// </summary>
        [TestMethod]
        public void Call_Parameter_DoesNotChangeGlobalWithSameName()
        {
            Canvas canvas = TestHelper.Run("int x = 9\nmethod int m int x\ncircle x\nend method\ncall m 4\ncircle x");

            Assert.AreEqual("4,9", Radii(canvas));
        }

        /// <summary>
        /// Variables declared inside the method work when it runs, and the method can change global variables.
        /// </summary>
        [TestMethod]
        public void Call_LocalAndGlobalVariables_Work()
        {
            Canvas canvas = TestHelper.Run(
                "int total = 1\nmethod int addOne\nint step = 1\ntotal = total + step\nend method\n" +
                "call addOne\ncall addOne\ncircle total");

            Assert.AreEqual("3", Radii(canvas));
        }

        /// <summary>
        /// A method can call another method, and each comes back to the right place.
        /// </summary>
        [TestMethod]
        public void Call_MethodCallingMethod_ComesBackToTheRightPlace()
        {
            Canvas canvas = TestHelper.Run(
                "method int inner\ncircle 2\nend method\n" +
                "method int outer\ncircle 1\ncall inner\ncircle 3\nend method\n" +
                "call outer\ncircle 4");

            Assert.AreEqual("1,2,3,4", Radii(canvas));
        }

        /// <summary>
        /// A method can be called inside a loop, with the loop variable as its value.
        /// </summary>
        [TestMethod]
        public void Call_InsideLoop_RunsEachTime()
        {
            Canvas canvas = TestHelper.Run("method int ring int r\ncircle r\nend method\nfor i = 1 to 3\ncall ring i * 10\nend for");

            Assert.AreEqual("10,20,30", Radii(canvas));
        }

        /// <summary>
        /// Values are split at spaces only where one value ends and the next begins, and commas
        /// or spaces inside brackets or text do not split.
        /// </summary>
        [TestMethod]
        public void SplitArguments_SplitsOnlyBetweenValues()
        {
            Assert.AreEqual("10|15", string.Join("|", Call.SplitArguments("10 15")));
            Assert.AreEqual("i * 10", string.Join("|", Call.SplitArguments("i * 10")));
            Assert.AreEqual("a + 1|(b - 2) * 3|\"x y\"", string.Join("|", Call.SplitArguments("a + 1 (b - 2) * 3 \"x y\"")));
            Assert.AreEqual("\"a, b\"|2 * (3 + 4)", string.Join("|", Call.SplitArguments("\"a, b\", 2 * (3 + 4)")));
            Assert.IsEmpty(Call.SplitArguments(""));
        }

        /// <summary>
        /// After the program finishes, no method call is left open.
        /// </summary>
        [TestMethod]
        public void Call_AfterRun_NoCallsLeftOpen()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram("method int ring\ncircle 5\nend method\ncall ring");
            program.Run();

            Assert.AreEqual(0, program.CallDepth);
            Assert.IsNull(program.CurrentMethod);
        }

        /// <summary>
        /// Calling a method that does not exist, or that is declared after the call, is a syntax error.
        /// </summary>
        [TestMethod]
        public void Call_UnknownMethod_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("call nope"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("call later\nmethod int later\nend method"));

            Assert.Contains("Line 1: There is no method called \"nope\"", e1.Message);
            Assert.Contains("Line 1: There is no method called \"later\"", e2.Message);
        }

        /// <summary>
        /// The wrong number of values, or no method name, is a syntax error.
        /// </summary>
        [TestMethod]
        public void Call_WrongNumberOfValues_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m int a, int b\nend method\ncall m 1"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m\nend method\ncall m 1"));
            ParserException e3 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("call"));

            Assert.Contains("Line 3: \"m\" needs 2 values but 1 was given", e1.Message);
            Assert.Contains("Line 3: \"m\" needs 0 values but 1 was given", e2.Message);
            Assert.Contains("Line 1: call needs a method name", e3.Message);
        }

        /// <summary>
        /// A run-time error inside a method reports the line inside the method.
        /// </summary>
        [TestMethod]
        public void Call_RuntimeErrorInsideMethod_ReportsMethodLine()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("method int m int r\ncircle r\nend method\ncall m 0"));

            Assert.Contains("Runtime error on line 2", e.Message);
        }
    }
}
