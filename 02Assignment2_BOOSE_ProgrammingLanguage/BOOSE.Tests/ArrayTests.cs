using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="BOOSE.Commands.Array"/>, <see cref="Poke"/> and <see cref="Peek"/> commands.
    /// </summary>
    [TestClass]
    public sealed class ArrayTests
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
        /// A value poked into an int array can be peeked back out.
        /// </summary>
        [TestMethod]
        public void IntArray_PokeThenPeek_GivesTheValue()
        {
            Assert.AreEqual("99", LastWritten("int x\narray int nums 10\npoke nums 5 = 99\npeek x = nums 5\nwrite x"));
        }

        /// <summary>
        /// Real arrays keep the decimal part: "£" + y gives £99.99, as in Dr Mullier's screenshot.
        /// </summary>
        [TestMethod]
        public void RealArray_PokeThenPeek_KeepsDecimals()
        {
            Assert.AreEqual("£99.99", LastWritten("real y\narray real prices 10\npoke prices 5 = 99.99\npeek y = prices 5\nwrite \"£\"+y"));
        }

        /// <summary>
        /// Every slot starts at 0.
        /// </summary>
        [TestMethod]
        public void NewArray_SlotsStartAtZero()
        {
            Assert.AreEqual("0", LastWritten("int x = 7\narray int nums 3\npeek x = nums 2\nwrite x"));
        }

        /// <summary>
        /// The index and the value can be expressions.
        /// </summary>
        [TestMethod]
        public void IndexAndValue_CanBeExpressions()
        {
            Assert.AreEqual("20", LastWritten("int i = 2\nint x\narray int nums 5\npoke nums i + 1 = i * 10\npeek x = nums 3\nwrite x"));
        }

        /// <summary>
        /// A real stored in an int array is cut down to its whole part.
        /// </summary>
        [TestMethod]
        public void IntArray_RealValue_IsCutDown()
        {
            Assert.AreEqual("7", LastWritten("int x\narray int nums 2\npoke nums 0 = 7.9\npeek x = nums 0\nwrite x"));
        }

        /// <summary>
        /// The factory makes Array, Poke and Peek objects.
        /// </summary>
        [TestMethod]
        public void Factory_MakesArrayCommands()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<BOOSE.Commands.Array>(factory.MakeCommand("array"));
            Assert.IsInstanceOfType<Poke>(factory.MakeCommand("poke"));
            Assert.IsInstanceOfType<Peek>(factory.MakeCommand("peek"));
        }

        /// <summary>
        /// An index outside the array is a run-time error that names the line and the range.
        /// </summary>
        [TestMethod]
        public void IndexOutsideArray_IsRuntimeError()
        {
            StoredProgramException e1 = Assert.ThrowsExactly<StoredProgramException>(
                () => TestHelper.Run("array int nums 10\npoke nums 10 = 1"));
            StoredProgramException e2 = Assert.ThrowsExactly<StoredProgramException>(
                () => TestHelper.Run("int x\narray int nums 10\npeek x = nums -1"));

            Assert.Contains("line 2", e1.Message);
            Assert.Contains("0 to 9", e1.Message);
            Assert.Contains("line 3", e2.Message);
        }

        /// <summary>
        /// An array size of 0 is a run-time error.
        /// </summary>
        [TestMethod]
        public void ArraySizeZero_IsRuntimeError()
        {
            Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("array int nums 0"));
        }

        /// <summary>
        /// Using an array that has not been declared, poking into an int, peeking into an
        /// undeclared variable and an unknown array type are all syntax errors.
        /// </summary>
        [TestMethod]
        public void WrongArrayCommands_AreSyntaxErrors()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run(
                "poke nums 5 = 99\nint x\npoke x 1 = 5\npeek total = nums 1\narray string words 10"));

            Assert.HasCount(4, e.Message.Split('\n'));
            Assert.Contains("Line 1: Array \"nums\" has not been declared", e.Message);
            Assert.Contains("Line 3: \"x\" is not an array", e.Message);
            Assert.Contains("Line 4: Variable \"total\" has not been declared", e.Message);
            Assert.Contains("Line 5: The array type must be int or real", e.Message);
        }

        /// <summary>
        /// An array cannot be used directly in an expression (peek must be used), which is a run-time error.
        /// </summary>
        [TestMethod]
        public void ArrayInExpression_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(
                () => TestHelper.Run("array int nums 3\nwrite nums"));

            Assert.Contains("use peek", e.Message);
        }
    }
}
