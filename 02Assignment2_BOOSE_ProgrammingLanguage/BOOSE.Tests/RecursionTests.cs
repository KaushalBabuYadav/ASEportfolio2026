using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for methods that call themselves (recursion) and for the limit on calls inside calls.
    /// </summary>
    [TestClass]
    public sealed class RecursionTests
    {
        /// <summary>The extra example program 4Methods/extraRecursion.boose (my own, not Dr Mullier's).</summary>
        private const string ExtraRecursion =
            "*Extra example (not one of Dr Mullier's): methods that call themselves.\n" +
            "*rings draws a circle, then calls itself with a smaller size until the size is 20.\n" +
            "method int rings int size\n" +
            "  circle size\n" +
            "  if size > 20\n" +
            "    call rings size - 20\n" +
            "  end if\n" +
            "end method\n" +
            "*fact works out a factorial: fact n = n * fact (n - 1).\n" +
            "method int fact int n\n" +
            "  if n <= 1\n" +
            "    fact = 1\n" +
            "  else\n" +
            "    call fact n - 1\n" +
            "    fact = n * fact\n" +
            "  end if\n" +
            "end method\n" +
            "pen 0,0,255\n" +
            "moveto 320,240\n" +
            "call rings 200\n" +
            "call fact 6\n" +
            "pen 255,0,0\n" +
            "moveto 10,10\n" +
            "write \"6! = \" + fact\n";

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
        /// A method that calls itself can work out a factorial: 5! = 120.
        /// </summary>
        [TestMethod]
        public void Recursion_Factorial_GivesTheRightResult()
        {
            Canvas canvas = TestHelper.Run(
                "method int fact int n\n" +
                "  if n <= 1\n    fact = 1\n  else\n    call fact n - 1\n    fact = n * fact\n  end if\n" +
                "end method\n" +
                "call fact 5\nwrite fact");

            Assert.AreEqual("120", ((TextShape)canvas.Shapes[0]).Text);
        }

        /// <summary>
        /// After an inner call returns, the outer call's parameter has its own value again, so the
        /// circles are drawn as 1, 2, 3 on the way back out.
        /// </summary>
        [TestMethod]
        public void Recursion_ParameterIsRestoredAfterInnerCall()
        {
            Canvas canvas = TestHelper.Run(
                "method int countdown int n\n" +
                "  if n > 0\n    call countdown n - 1\n    circle n\n  end if\n" +
                "end method\n" +
                "call countdown 3");

            Assert.AreEqual("1,2,3", Radii(canvas));
        }

        /// <summary>
        /// A variable declared inside the method is also restored after an inner call.
        /// </summary>
        [TestMethod]
        public void Recursion_LocalVariableIsRestoredAfterInnerCall()
        {
            Canvas canvas = TestHelper.Run(
                "method int rings int n\n" +
                "  int size = n * 10\n" +
                "  if n > 1\n    call rings n - 1\n  end if\n" +
                "  circle size\n" +
                "end method\n" +
                "call rings 3");

            Assert.AreEqual("10,20,30", Radii(canvas));
        }

        /// <summary>
        /// The method's result (a global variable) is not restored, so each level can use the result
        /// of the level below it.
        /// </summary>
        [TestMethod]
        public void Recursion_ResultIsPassedBackUp()
        {
            Canvas canvas = TestHelper.Run(
                "method int sumTo int n\n" +
                "  sumTo = 0\n" +
                "  if n > 0\n    call sumTo n - 1\n    sumTo = sumTo + n\n  end if\n" +
                "end method\n" +
                "call sumTo 10\nwrite sumTo");

            Assert.AreEqual("55", ((TextShape)canvas.Shapes[0]).Text);
        }

        /// <summary>
        /// The extra example draws 10 blue rings (200 down to 20) with a recursive method and writes "6! = 720".
        /// </summary>
        [TestMethod]
        public void ExtraRecursionExample_DrawsRingsAndWritesFactorial()
        {
            Canvas canvas = TestHelper.Run(ExtraRecursion);

            Assert.AreEqual("200,180,160,140,120,100,80,60,40,20", Radii(canvas));
            Assert.AreEqual(new CircleShape(320, 240, 200, false, new Colour(0, 0, 255)), canvas.Shapes[0]);
            Assert.AreEqual(new TextShape(10, 10, "6! = 720", new Colour(255, 0, 0)), canvas.Shapes[10]);
        }

        /// <summary>
        /// When the program finishes, every call has returned.
        /// </summary>
        [TestMethod]
        public void Recursion_AfterRun_NoCallsLeftOpen()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram(
                "method int down int n\nif n > 0\ncall down n - 1\nend if\nend method\ncall down 50");
            program.Run();

            Assert.AreEqual(0, program.CallDepth);
        }

        /// <summary>
        /// A method that calls itself forever is stopped with a run-time error at the call limit.
        /// </summary>
        [TestMethod]
        public void Recursion_Forever_IsStoppedAtCallLimit()
        {
            var program = new StoredProgram(new Canvas()) { MaxCallDepth = 50 };
            new Parser(new CommandFactory(), program).ParseProgram("method int forever\ncall forever\nend method\ncall forever");

            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => program.Run());

            Assert.Contains("Runtime error on line 2", e.Message);
            Assert.Contains("more than 50 calls inside calls", e.Message);
            Assert.Contains("\"forever\" may be calling itself forever", e.Message);
        }

        /// <summary>
        /// The default call limit is 1000, and deep (but finite) recursion below it works.
        /// </summary>
        [TestMethod]
        public void Recursion_DefaultLimit_AllowsDeepCalls()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram(
                "method int down int n\nif n > 0\ncall down n - 1\nend if\nend method\ncall down 900");
            program.Run();

            Assert.AreEqual(1000, program.MaxCallDepth);
            Assert.AreEqual(0, program.CallDepth);
        }
    }
}
