using BOOSE.BOOSEarchitecture;
using BOOSE.Commands;
using BOOSE.Drawing;
using BOOSE.Exceptions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for if, else and end if, including the syntax errors for badly matched blocks.
    /// </summary>
    [TestClass]
    public sealed class IfTests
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
        /// When the condition is true, the lines inside the if run.
        /// </summary>
        [TestMethod]
        public void If_TrueCondition_RunsLinesInside()
        {
            Canvas canvas = TestHelper.Run("int x = 5\nif x < 10\ncircle 10\nend if\ncircle 30");

            Assert.AreEqual("10,30", Radii(canvas));
        }

        /// <summary>
        /// When the condition is false, the lines inside the if are skipped.
        /// </summary>
        [TestMethod]
        public void If_FalseCondition_SkipsLinesInside()
        {
            Canvas canvas = TestHelper.Run("int x = 50\nif x < 10\ncircle 10\nend if\ncircle 30");

            Assert.AreEqual("30", Radii(canvas));
        }

        /// <summary>
        /// With an else, only the true part runs when the condition is true.
        /// </summary>
        [TestMethod]
        public void IfElse_TrueCondition_RunsOnlyTruePart()
        {
            Canvas canvas = TestHelper.Run("int x = 5\nif x == 5\ncircle 10\nelse\ncircle 20\nend if\ncircle 30");

            Assert.AreEqual("10,30", Radii(canvas));
        }

        /// <summary>
        /// With an else, only the else part runs when the condition is false.
        /// </summary>
        [TestMethod]
        public void IfElse_FalseCondition_RunsOnlyElsePart()
        {
            Canvas canvas = TestHelper.Run("int x = 6\nif x == 5\ncircle 10\nelse\ncircle 20\nend if\ncircle 30");

            Assert.AreEqual("20,30", Radii(canvas));
        }

        /// <summary>
        /// Conditions can use &amp;&amp; and ||, and the if can be inside another if.
        /// </summary>
        [TestMethod]
        public void NestedIfs_WithAndOr_RunTheRightLines()
        {
            Canvas canvas = TestHelper.Run(
                "int a = 3\nint b = 7\n" +
                "if a > 1 && b > 1\n" +
                "  if a > 5 || b > 5\ncircle 10\nelse\ncircle 20\nend if\n" +
                "  circle 30\n" +
                "end if");

            Assert.AreEqual("10,30", Radii(canvas));
        }

        /// <summary>
        /// At compile time the if, else and end are linked: the if jumps to its else and the else to the end.
        /// </summary>
        [TestMethod]
        public void IfElse_Compile_LinksTheBlock()
        {
            var program = new StoredProgram(new Canvas());
            new Parser(new CommandFactory(), program).ParseProgram("if 1 < 2\ncircle 10\nelse\ncircle 20\nend if");

            var ifCommand = (If)program[0];
            var elseCommand = (Else)program[2];
            var end = (End)program[4];
            Assert.AreEqual(2, ifCommand.EndPosition);
            Assert.AreSame(elseCommand, ifCommand.ElseCommand);
            Assert.AreEqual(4, elseCommand.EndPosition);
            Assert.AreSame(elseCommand, end.CorrespondingCommand);
            Assert.IsEmpty(program.OpenBlocks);
        }

        /// <summary>
        /// A condition that does not give true or false is a run-time error.
        /// </summary>
        [TestMethod]
        public void If_ConditionNotTrueOrFalse_IsRuntimeError()
        {
            StoredProgramException e = Assert.ThrowsExactly<StoredProgramException>(() => TestHelper.Run("int x = 5\nif x + 1\ncircle 10\nend if"));

            Assert.Contains("Runtime error on line 2", e.Message);
            Assert.Contains("not true or false", e.Message);
        }

        /// <summary>
        /// An if without a condition is a syntax error.
        /// </summary>
        [TestMethod]
        public void If_WithoutCondition_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if\ncircle 10\nend if"));

            Assert.Contains("Line 1: if needs a condition", e.Message);
        }

        /// <summary>
        /// A mistake in the condition gives one error only, not an extra error at the end if.
        /// </summary>
        [TestMethod]
        public void If_UndeclaredVariable_GivesOneError()
        {
            var program = new StoredProgram(new Canvas());
            var parser = new Parser(new CommandFactory(), program);

            Assert.ThrowsExactly<ParserException>(() => parser.ParseProgram("if size > 1\ncircle 10\nend if"));

            Assert.HasCount(1, parser.Errors);
            Assert.Contains("Line 1", parser.Errors[0]);
            Assert.Contains("\"size\"", parser.Errors[0]);
        }

        /// <summary>
        /// An if with no end if is a syntax error reported at the if's line.
        /// </summary>
        [TestMethod]
        public void If_WithoutEndIf_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 5\nif 1 < 2\ncircle 10"));

            Assert.Contains("Line 2: This if has no \"end if\"", e.Message);
        }

        /// <summary>
        /// An end if with no if, and an else with no if, are syntax errors.
        /// </summary>
        [TestMethod]
        public void EndIfOrElse_WithoutIf_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("circle 10\nend if"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("else\ncircle 10"));

            Assert.Contains("Line 2: \"end if\" has no matching if", e1.Message);
            Assert.Contains("Line 1: else has no matching if", e2.Message);
        }

        /// <summary>
        /// An if can only have one else.
        /// </summary>
        [TestMethod]
        public void If_WithTwoElses_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nelse\ncircle 20\nelse\ncircle 30\nend if"));

            Assert.Contains("Line 5: The if on line 1 already has an else on line 3", e.Message);
        }

        /// <summary>
        /// "end while" cannot close an if, and "end" needs if, while or for after it.
        /// </summary>
        [TestMethod]
        public void End_WrongWord_IsSyntaxError()
        {
            ParserException e1 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nend while\nend if"));
            ParserException e2 = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nend\nend if"));

            Assert.Contains("Line 3: \"end while\" does not match the if on line 1", e1.Message);
            Assert.Contains("Line 3: end must be followed by if, while, for or method", e2.Message);
        }

        /// <summary>
        /// else does not take parameters.
        /// </summary>
        [TestMethod]
        public void Else_WithParameters_IsSyntaxError()
        {
            ParserException e = Assert.ThrowsExactly<ParserException>(() => TestHelper.Run("if 1 < 2\ncircle 10\nelse 5\ncircle 20\nend if"));

            Assert.Contains("Line 3: else does not take parameters", e.Message);
        }
    }
}
