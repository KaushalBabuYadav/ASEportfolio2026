using BOOSE.Exceptions;
using BOOSE.Expressions;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for the expression engine (<see cref="ExpressionParser"/>, the expression
    /// nodes and <see cref="BooseValue"/>), without a program.
    /// </summary>
    [TestClass]
    public sealed class ExpressionTests
    {
        /// <summary>
        /// Works out an expression where a, b and pi are variables with fixed values.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The result as BOOSE shows it.</returns>
        private static string Eval(string expression)
        {
            var variables = new Dictionary<string, BooseValue>
            {
                ["a"] = BooseValue.FromInt(7),
                ["b"] = BooseValue.FromInt(2),
                ["pi"] = BooseValue.FromReal(3.14159)
            };

            return ExpressionParser.Parse(expression).Evaluate(name => variables[name]).ToString();
        }

        /// <summary>
        /// * and / are done before + and -, and brackets change the order.
        /// </summary>
        [TestMethod]
        public void Precedence_MultiplyBeforeAdd_AndBrackets()
        {
            Assert.AreEqual("14", Eval("2 + 3 * 4"));
            Assert.AreEqual("20", Eval("(2 + 3) * 4"));
            Assert.AreEqual("1", Eval("10 - 6 - 3"));
        }

        /// <summary>
        /// int with int gives an int (7 / 2 is 3); a real anywhere gives a real.
        /// </summary>
        [TestMethod]
        public void IntAndReal_Arithmetic()
        {
            Assert.AreEqual("3", Eval("a / b"));
            Assert.AreEqual("1", Eval("a % b"));
            Assert.AreEqual("3.5", Eval("7.0 / 2"));
            Assert.AreEqual("-5", Eval("-a + b"));
        }

        /// <summary>
        /// Reals always show a decimal point and at most 10 decimal places, as in
        /// Dr Mullier's 2unrestrictedReals example (155.0 and 174.044086).
        /// </summary>
        [TestMethod]
        public void Reals_FormattedLikeTheExamples()
        {
            Assert.AreEqual("155.0", Eval("15.5 * 10.0"));
            Assert.AreEqual("174.044086", Eval("2 * pi * 27.7"));
        }

        /// <summary>
        /// + with text joins the text and the value, e.g. "£" + 99.99 gives £99.99.
        /// </summary>
        [TestMethod]
        public void Text_PlusJoinsText()
        {
            Assert.AreEqual("£99.99", Eval("\"£\" + 99.99"));
            Assert.AreEqual("a is 7", Eval("\"a is \" + a"));
        }

        /// <summary>
        /// Comparisons give true or false; = and == both mean "equal to".
        /// </summary>
        [TestMethod]
        public void Comparisons_GiveTrueOrFalse()
        {
            Assert.AreEqual("true", Eval("a > b"));
            Assert.AreEqual("false", Eval("a < b"));
            Assert.AreEqual("true", Eval("a = 7"));
            Assert.AreEqual("true", Eval("b == 2.0"));
            Assert.AreEqual("true", Eval("a <> b && b <= 2"));
        }

        /// <summary>
        /// Dividing by zero is an ExpressionException.
        /// </summary>
        [TestMethod]
        public void DivisionByZero_ThrowsExpressionException()
        {
            ExpressionException e = Assert.ThrowsExactly<ExpressionException>(() => Eval("a / 0"));

            Assert.Contains("zero", e.Message);
        }

        /// <summary>
        /// Badly written expressions are ExpressionExceptions.
        /// </summary>
        [TestMethod]
        public void BadlyWrittenExpressions_ThrowExpressionException()
        {
            Assert.ThrowsExactly<ExpressionException>(() => ExpressionParser.Parse("2 +"));
            Assert.ThrowsExactly<ExpressionException>(() => ExpressionParser.Parse("(2 + 3"));
            Assert.ThrowsExactly<ExpressionException>(() => ExpressionParser.Parse("2 3"));
            Assert.ThrowsExactly<ExpressionException>(() => ExpressionParser.Parse("\"no end"));
            Assert.ThrowsExactly<ExpressionException>(() => ExpressionParser.Parse("2 # 3"));
        }
    }
}
