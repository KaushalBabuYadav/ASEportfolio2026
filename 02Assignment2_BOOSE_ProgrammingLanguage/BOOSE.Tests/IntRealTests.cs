using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Int"/>, <see cref="Real"/> and <see cref="Assignment"/> commands.
    /// </summary>
    [TestClass]
    public sealed class IntRealTests
    {
        /// <summary>
        /// Runs a program and returns the text of the last thing written.
        /// </summary>
        /// <param name="program">The program.</param>
        /// <returns>The text of the last TextShape.</returns>
        private static string LastWritten(string program)
        {
            Canvas canvas = TestHelper.Run(program);
            return ((TextShape)canvas.Shapes[canvas.Shapes.Count - 1]).Text;
        }

        /// <summary>
        /// An int variable can be used as a drawing parameter.
        /// </summary>
        [TestMethod]
        public void Int_DeclaredWithValue_CanBeUsedInCommands()
        {
            Canvas canvas = TestHelper.Run("int radius = 50\nmoveto 100,100\ncircle radius");

            Assert.AreEqual(new CircleShape(100, 100, 50, false, Colour.Black), canvas.Shapes[0]);
        }

        /// <summary>
        /// An int without a value starts at 0, and an assignment changes it.
        /// </summary>
        [TestMethod]
        public void Int_WithoutValue_StartsAtZero_AndAssignmentChangesIt()
        {
            var canvas = new Canvas();
            var program = new StoredProgram(canvas);
            new Parser(new CommandFactory(), program).ParseProgram("int width\nint radius = 50\nwidth = 2*radius");

            program.Run();

            Assert.AreEqual("100", program.GetVarValue("width"));
            Assert.AreEqual("50", program.GetVarValue("radius"));
        }

        /// <summary>
        /// The factory makes Int, Real and Assignment objects for "int", "real" and "=".
        /// </summary>
        [TestMethod]
        public void Factory_MakesVariableCommands()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<Int>(factory.MakeCommand("int"));
            Assert.IsInstanceOfType<Real>(factory.MakeCommand("real"));
            Assert.IsInstanceOfType<Assignment>(factory.MakeCommand("="));
        }

        /// <summary>
        /// An assignment can use the variable's own value: count = count + 1.
        /// </summary>
        [TestMethod]
        public void Assignment_UsesOwnValue()
        {
            Assert.AreEqual("2", LastWritten("int count = 1\ncount = count + 1\nwrite count"));
        }

        /// <summary>
        /// A real value stored in an int is cut down to its whole part.
        /// </summary>
        [TestMethod]
        public void Int_RealValue_IsCutDown()
        {
            Assert.AreEqual("7", LastWritten("int x = 7.9\nwrite x"));
        }

        /// <summary>
        /// Reals keep their decimal part and are written with a decimal point.
        /// </summary>
        [TestMethod]
        public void Real_Values_WrittenWithDecimalPoint()
        {
            Assert.AreEqual("155.0", LastWritten("real length = 15.5\nreal width = 10.0\nwrite length * width"));
            Assert.AreEqual("5.0", LastWritten("real r = 5\nwrite r"));
            Assert.AreEqual("0.0", LastWritten("real another\nwrite another"));
        }

        /// <summary>
        /// Variables can be used for colours: pen colour,0,0.
        /// </summary>
        [TestMethod]
        public void Int_UsedInPen_SetsColour()
        {
            Canvas canvas = TestHelper.Run("int colour = 255\npen colour,0,0");

            Assert.AreEqual(new Colour(255, 0, 0), canvas.PenColour);
        }

        /// <summary>
        /// Declaring the same variable twice is a syntax error on the second line.
        /// </summary>
        [TestMethod]
        public void Int_DeclaredTwice_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int x\nreal x"));

            Assert.Contains("Line 2", e.Message);
            Assert.Contains("already been declared", e.Message);
        }

        /// <summary>
        /// Assigning to, or using, a variable that has not been declared is a syntax error.
        /// </summary>
        [TestMethod]
        public void UndeclaredVariables_AreSyntaxErrors()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("total = 5"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int x = y + 1"));

            Assert.Contains("total", e1.Message);
            Assert.Contains("\"y\"", e2.Message);
        }

        /// <summary>
        /// A variable name must start with a letter or _.
        /// </summary>
        [TestMethod]
        public void Int_InvalidName_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int 2x = 5"));

            Assert.Contains("not a valid variable name", e.Message);
        }

        /// <summary>
        /// Giving an int a text value compiles but is a run-time error.
        /// </summary>
        [TestMethod]
        public void Int_TextValue_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("int x = \"abc\""));

            Assert.Contains("line 1", e.Message);
        }
    }
}
