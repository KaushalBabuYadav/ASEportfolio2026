using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="Parser"/>: comments, blank lines and the syntax error list.
    /// </summary>
    [TestClass]
    public sealed class ParserTests
    {
        /// <summary>
        /// Every unknown command is reported, each with its own line number, in one ParserException.
        /// </summary>
        [TestMethod]
        public void ParseProgram_UnknownCommands_ListsEveryErrorWithLineNumber()
        {
            var program = new StoredProgram(new Canvas());
            var parser = new Parser(new CommandFactory(), program);

            ParserException e = Assert.ThrowsExactly<ParserException>(
                () => parser.ParseProgram("* a comment\nxmoveto 1,2\n\nfoo"));

            Assert.Contains("Line 2", e.Message);
            Assert.Contains("Line 4", e.Message);
            Assert.HasCount(2, parser.Errors);
        }

        /// <summary>
        /// A program with only comments, blank lines and a byte-order mark has no errors and no commands.
        /// </summary>
        [TestMethod]
        public void ParseProgram_CommentsAndBlankLinesOnly_NoErrorsAndNoCommands()
        {
            var program = new StoredProgram(new Canvas());
            var parser = new Parser(new CommandFactory(), program);

            parser.ParseProgram("\uFEFF*comment one\r\n\r\n   \n*comment two");

            Assert.IsEmpty(parser.Errors);
            Assert.IsEmpty(program);
        }

        /// <summary>
        /// Parsing an empty line on its own throws a ParserException.
        /// </summary>
        [TestMethod]
        public void ParseCommand_EmptyLine_ThrowsParserException()
        {
            var parser = new Parser(new CommandFactory(), new StoredProgram(new Canvas()));

            Assert.ThrowsExactly<ParserException>(() => parser.ParseCommand("   "));
        }
    }
}
