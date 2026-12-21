using BOOSE.BOOSEarchitecture;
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
    }
}
