using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="StoredProgram"/>.
    /// </summary>
    [TestClass]
    public sealed class StoredProgramTests
    {
        /// <summary>
        /// A new program is empty, so there are no commands left and running it does nothing.
        /// </summary>
        [TestMethod]
        public void NewProgram_HasNoCommandsLeftAndRuns()
        {
            var program = new StoredProgram(new Canvas());

            Assert.IsFalse(program.Commandsleft());
            program.Run();
            Assert.AreEqual(0, program.PC);
        }

        /// <summary>
        /// Asking for a variable that does not exist throws a StoredProgramException.
        /// </summary>
        [TestMethod]
        public void GetVarValue_MissingVariable_ThrowsStoredProgramException()
        {
            var program = new StoredProgram(new Canvas());

            Assert.IsFalse(program.VariableExists("total"));
            Assert.ThrowsExactly<StoredProgramException>(() => program.GetVarValue("total"));
        }

        /// <summary>
        /// A literal number is not an expression and evaluates to itself.
        /// </summary>
        [TestMethod]
        public void EvaluateExpression_LiteralNumber_ReturnsTheNumber()
        {
            var program = new StoredProgram(new Canvas());

            Assert.IsFalse(program.IsExpression("150"));
            Assert.AreEqual("150", program.EvaluateExpression(" 150 "));
        }

        /// <summary>
        /// A program cannot be created without a canvas.
        /// </summary>
        [TestMethod]
        public void Constructor_NullCanvas_ThrowsArgumentNullException()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => new StoredProgram(null!));
        }
    }
}
