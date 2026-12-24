using BOOSE.BOOSEarchitecture;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the boolean command and the words true and false.
    /// </summary>
    [TestClass]
    public sealed class BooleanTests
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
        /// A boolean can be given the result of a comparison.
        /// </summary>
        [TestMethod]
        public void Boolean_GivenComparison_HoldsResult()
        {
            Assert.AreEqual("true", LastWritten("int radius = 60\nboolean big = radius > 50\nwrite big"));
            Assert.AreEqual("false", LastWritten("int radius = 40\nboolean big = radius > 50\nwrite big"));
        }

        /// <summary>
        /// A boolean without a value starts as false, and true and false can be assigned.
        /// </summary>
        [TestMethod]
        public void Boolean_WithoutValue_IsFalse_AndCanBeAssigned()
        {
            Assert.AreEqual("false", LastWritten("boolean done\nwrite done"));
            Assert.AreEqual("true", LastWritten("boolean done\ndone = true\nwrite done"));
            Assert.AreEqual("false", LastWritten("boolean done = TRUE\ndone = false\nwrite done"));
        }

        /// <summary>
        /// A boolean cannot hold a number: this is found when the program runs.
        /// </summary>
        [TestMethod]
        public void Boolean_GivenNumber_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("boolean done = 5"));

            Assert.Contains("Runtime error on line 1", e.Message);
            Assert.Contains("not true or false", e.Message);
        }

        /// <summary>
        /// true and false cannot be used as variable names.
        /// </summary>
        [TestMethod]
        public void TrueAndFalse_CannotBeVariableNames()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("int true = 1"));

            Assert.Contains("means true or false", e.Message);
        }

        /// <summary>
        /// A boolean variable can be used as the condition of an if.
        /// </summary>
        [TestMethod]
        public void Boolean_CanBeUsedAsCondition()
        {
            Canvas canvas = TestHelper.Run("boolean big = 10 > 5\nif big\ncircle 10\nend if\nif !big\ncircle 20\nend if");

            Assert.HasCount(1, canvas.Shapes);
            Assert.AreEqual(10, ((CircleShape)canvas.Shapes[0]).Radius);
        }
    }
}
