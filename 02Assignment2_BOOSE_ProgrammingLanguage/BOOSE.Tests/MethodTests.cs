using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for method … end method: declaring methods, their parameters and local variables.
    /// </summary>
    [TestClass]
    public sealed class MethodTests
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
        /// Compiles a program (without running it) and returns it.
        /// </summary>
        /// <param name="text">The program text.</param>
        /// <returns>The compiled program.</returns>
        private static StoredProgram Compile(string text)
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram(text);
            return program;
        }

        /// <summary>
        /// When the program runs into a method, the method's lines are skipped.
        /// </summary>
        [TestMethod]
        public void Method_LinesAreSkippedWhenReached()
        {
            Canvas canvas = TestHelper.Run("circle 10\nmethod int drawBig\ncircle 99\nend method\ncircle 20");

            Assert.AreEqual("10,20", Radii(canvas));
        }

        /// <summary>
        /// The method's line is read into its type, name and parameters, and the method is added to the program.
        /// </summary>
        [TestMethod]
        public void Method_Header_IsRead()
        {
            StoredProgram program = Compile("method int testMethod int one, real two\nend method");

            Method method = program.GetMethod("testMethod");
            Assert.AreEqual("int", method.Type);
            Assert.AreEqual("testMethod", method.MethodName);
            Assert.HasCount(2, method.ParameterVariables);
            Assert.IsInstanceOfType<Int>(method.ParameterVariables[0]);
            Assert.IsInstanceOfType<Real>(method.ParameterVariables[1]);
            Assert.AreEqual("one,two", string.Join(",", method.LocalVariables));
            Assert.AreEqual(1, method.EndPosition);
        }

        /// <summary>
        /// A method without parameters is allowed, and its local variables are recorded.
        /// </summary>
        [TestMethod]
        public void Method_WithoutParameters_RecordsLocalVariables()
        {
            StoredProgram program = Compile("method real area\nreal r = 2.5\nint n\nend method");

            Method method = program.GetMethod("area");
            Assert.IsEmpty(method.ParameterVariables);
            Assert.AreEqual("r,n", string.Join(",", method.LocalVariables));
        }

        /// <summary>
        /// A parameter or local variable can have the same name as a global variable without an error,
        /// and outside the method the name still means the global variable.
        /// </summary>
        [TestMethod]
        public void Method_LocalNames_DoNotClashWithGlobals()
        {
            Canvas canvas = TestHelper.Run("int size = 5\nmethod int m int size\nint extra = size\nend method\ncircle size");

            Assert.AreEqual("5", Radii(canvas));
        }

        /// <summary>
        /// A variable declared inside a method cannot be used after "end method".
        /// </summary>
        [TestMethod]
        public void Method_LocalVariable_NotVisibleOutside()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m\nint inside = 1\nend method\ncircle inside"));

            Assert.Contains("Line 4", e.Message);
            Assert.Contains("\"inside\"", e.Message);
        }

        /// <summary>
        /// Inside a method, global variables declared before it can be used.
        /// </summary>
        [TestMethod]
        public void Method_CanUseGlobalVariables()
        {
            StoredProgram program = Compile("int total = 3\nmethod int m\ntotal = total + 1\nend method");

            Assert.IsTrue(program.MethodExists("m"));
        }

        /// <summary>
        /// Two methods with the same name, or a parameter used twice, are syntax errors.
        /// </summary>
        [TestMethod]
        public void Method_DuplicateNames_AreSyntaxErrors()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m\nend method\nmethod int m\nend method"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m int a, int a\nend method"));

            Assert.Contains("Line 3: A method called \"m\" has already been declared", e1.Message);
            Assert.Contains("Line 1: The parameter \"a\" is used twice", e2.Message);
        }

        /// <summary>
        /// A method line written the wrong way is a syntax error.
        /// </summary>
        [TestMethod]
        public void Method_BadHeader_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method testMethod\nend method"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method text m\nend method"));
            ParserException e3 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m int\nend method"));

            Assert.Contains("Line 1: method must be written like: method int name int a, int b", e1.Message);
            Assert.Contains("Line 1: The type must be int or real, not \"text\"", e2.Message);
            Assert.Contains("Line 1: Each parameter must be written as a type and a name", e3.Message);
        }

        /// <summary>
        /// A method with no end method, and an end method with no method, are syntax errors.
        /// </summary>
        [TestMethod]
        public void Method_BadlyMatched_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int m\ncircle 10"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 10\nend method"));

            Assert.Contains("Line 1: This method has no \"end method\"", e1.Message);
            Assert.Contains("Line 2: \"end method\" has no matching method", e2.Message);
        }

        /// <summary>
        /// A method cannot be declared inside an if, a loop or another method.
        /// </summary>
        [TestMethod]
        public void Method_InsideAnotherBlock_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\nmethod int m\nend method\nend if"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("method int a\nmethod int b\nend method\nend method"));

            Assert.Contains("Line 2: A method cannot be declared inside the if on line 1", e1.Message);
            Assert.Contains("Line 2: A method cannot be declared inside the method on line 1", e2.Message);
        }
    }
}
