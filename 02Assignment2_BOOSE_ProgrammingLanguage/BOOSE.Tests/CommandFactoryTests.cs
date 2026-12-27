using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="CommandFactory"/>.
    /// </summary>
    [TestClass]
    public sealed class CommandFactoryTests
    {
        /// <summary>
        /// Asking for a command that is not part of BOOSE throws a FactoryException that names it.
        /// </summary>
        [TestMethod]
        public void MakeCommand_UnknownCommand_ThrowsFactoryException()
        {
            var factory = new CommandFactory();

            FactoryException e = Assert.ThrowsExactly<FactoryException>(() => factory.MakeCommand("xmoveto"));

            Assert.Contains("xmoveto", e.Message);
        }

        /// <summary>
        /// The factory makes the Feature 3 commands (boolean, if, else, end, while, for) and Feature 4 (method, call) and sets their names.
        /// </summary>
        [TestMethod]
        public void MakeCommand_IfsAndLoops_MakesTheRightCommands()
        {
            var factory = new CommandFactory();

            Assert.IsInstanceOfType<Commands.Boolean>(factory.MakeCommand("boolean"));
            Assert.IsInstanceOfType<If>(factory.MakeCommand("IF"));
            Assert.IsInstanceOfType<Else>(factory.MakeCommand("else"));
            Assert.IsInstanceOfType<End>(factory.MakeCommand("end"));
            Assert.IsInstanceOfType<While>(factory.MakeCommand("while"));
            Assert.IsInstanceOfType<For>(factory.MakeCommand("for"));
            Assert.IsInstanceOfType<Method>(factory.MakeCommand("method"));
            Assert.IsInstanceOfType<Call>(factory.MakeCommand("call"));
            Assert.AreEqual("while", ((Command)factory.MakeCommand(" While ")).Name);
        }
    }
}
