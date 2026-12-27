using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the value a method gives back (the global variable with the method's name),
    /// and Dr Mullier's 4Methods example programs (copied exactly, including the byte order mark).
    /// </summary>
    [TestClass]
    public sealed class MethodReturnTests
    {
        /// <summary>The example program 4Methods/1restrictedMethods.boose (only a comment).</summary>
        private const string RestrictedMethods =
            "\uFEFF*restricted version does not have methods.";

        /// <summary>The example program 4Methods/1unrestrictedMethods.boose.</summary>
        private const string UnrestrictedMethods =
            "\uFEFFmethod int testMethod int one, int two\r\n" +
            "  testMethod = one * two\r\n" +
            "end method\r\n" +
            "int global = 55\r\n" +
            "call testMethod 10 15\r\n" +
            "moveto 200,200\r\n" +
            "write testMethod\r\n" +
            "circle testMethod\r\n" +
            "rect global, global";

        /// <summary>
        /// Returns the text of every TextShape drawn, separated by "|".
        /// </summary>
        /// <param name="canvas">The canvas after the program has run.</param>
        /// <returns>The texts.</returns>
        private static string Texts(Canvas canvas)
        {
            return string.Join("|", canvas.Shapes.OfType<TextShape>().Select(t => t.Text));
        }

        /// <summary>
        /// Declaring a method also declares a global variable with the method's name and type, starting at 0.
        /// </summary>
        [TestMethod]
        public void Method_DeclaresGlobalResultVariable()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram("method int count\nend method\nmethod real area\nend method");

            Assert.IsInstanceOfType<Int>(program.GetVariable("count"));
            Assert.IsInstanceOfType<Real>(program.GetVariable("area"));
            Assert.AreSame(program.GetVariable("count"), program.GetMethod("count").ReturnVariable);
            Assert.AreEqual("0", program.GetVarValue("count"));
        }

        /// <summary>
        /// The method sets its result by assigning to its own name, and the caller can use it in expressions.
        /// </summary>
        [TestMethod]
        public void Method_Result_CanBeUsedAfterTheCall()
        {
            Canvas canvas = TestHelper.Run("method int square int n\nsquare = n * n\nend method\ncall square 4\ncircle square + 1\nwrite square");

            Assert.AreEqual(17, ((CircleShape)canvas.Shapes[0]).Radius);
            Assert.AreEqual("16", Texts(canvas));
        }

        /// <summary>
        /// A real method keeps decimals in its result; an int method cuts them off.
        /// </summary>
        [TestMethod]
        public void Method_ResultType_ConvertsValue()
        {
            Canvas canvas = TestHelper.Run(
                "method real halfR int n\nhalfR = n / 2.0\nend method\n" +
                "method int halfI int n\nhalfI = n / 2.0\nend method\n" +
                "call halfR 7\ncall halfI 7\nwrite halfR\nwrite halfI");

            Assert.AreEqual("3.5|3", Texts(canvas));
        }

        /// <summary>
        /// Each call replaces the previous result.
        /// </summary>
        [TestMethod]
        public void Method_EachCall_ReplacesResult()
        {
            Canvas canvas = TestHelper.Run("method int double int n\ndouble = n * 2\nend method\ncall double 3\nwrite double\ncall double 10\nwrite double");

            Assert.AreEqual("6|20", Texts(canvas));
        }

        /// <summary>
        /// A method cannot have the same name as a variable that already exists.
        /// </summary>
        [TestMethod]
        public void Method_NameUsedByVariable_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int area = 1\nmethod int area\nend method"));

            Assert.Contains("Line 2: \"area\" is already a variable, so it cannot also be a method name", e.Message);
        }

        /// <summary>
        /// 1restrictedMethods is only a comment, so it runs and draws nothing.
        /// </summary>
        [TestMethod]
        public void RestrictedMethods_RunsAndDrawsNothing()
        {
            Canvas canvas = TestHelper.Run(RestrictedMethods);

            Assert.IsEmpty(canvas.Shapes);
        }

        /// <summary>
        /// 1unrestrictedMethods: testMethod 10 15 gives 150, so it writes "150" and draws a circle of
        /// radius 150 at (200,200), then a 55 by 55 square using the global variable.
        /// </summary>
        [TestMethod]
        public void UnrestrictedMethods_WritesAndDrawsTheResult()
        {
            Canvas canvas = TestHelper.Run(UnrestrictedMethods);

            Assert.HasCount(3, canvas.Shapes);
            Assert.AreEqual("150", ((TextShape)canvas.Shapes[0]).Text);
            Assert.AreEqual(200, ((TextShape)canvas.Shapes[0]).X);
            Assert.AreEqual(new CircleShape(200, 200, 150, false, Colour.Black), canvas.Shapes[1]);
            Assert.AreEqual(new RectShape(200, 200, 55, 55, false, Colour.Black), canvas.Shapes[2]);
        }
    }
}
