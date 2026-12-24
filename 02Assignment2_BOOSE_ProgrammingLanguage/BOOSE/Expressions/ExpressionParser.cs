using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>
    /// Turns expression text into a tree of <see cref="ExpressionNode"/> objects, using
    /// recursive descent. Operator precedence, from lowest to highest:
    /// || ; &amp;&amp; ; comparisons (= == != &lt;&gt; &lt; &gt; &lt;= &gt;=) ; + - ; * / % ;
    /// unary - + ! ; numbers, "text", names and ( brackets ).
    /// </summary>
    public sealed class ExpressionParser
    {
        private readonly List<Token> tokens;
        private int position;

        private ExpressionParser(List<Token> tokens)
        {
            this.tokens = tokens;
        }

        /// <summary>
        /// Parses a whole expression.
        /// </summary>
        /// <param name="expression">The expression, e.g. "2 * pi * radius".</param>
        /// <returns>The root of the expression tree.</returns>
        /// <exception cref="ExpressionException">Thrown if the expression is empty or badly formed.</exception>
        public static ExpressionNode Parse(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                throw new ExpressionException("The expression is empty");
            }

            var parser = new ExpressionParser(Tokenizer.Tokenize(expression));
            ExpressionNode root = parser.ParseOr();
            if (parser.Current.Type != TokenType.End)
            {
                throw new ExpressionException($"Unexpected \"{parser.Current.Text}\" in \"{expression.Trim()}\"");
            }

            return root;
        }

        private Token Current => tokens[position];

        private bool IsOperator(params string[] ops)
        {
            return Current.Type == TokenType.Operator && ops.Contains(Current.Text);
        }

        private ExpressionNode ParseOr()
        {
            ExpressionNode node = ParseAnd();
            while (IsOperator("||"))
            {
                position++;
                node = new BinaryNode("||", node, ParseAnd());
            }

            return node;
        }

        private ExpressionNode ParseAnd()
        {
            ExpressionNode node = ParseComparison();
            while (IsOperator("&&"))
            {
                position++;
                node = new BinaryNode("&&", node, ParseComparison());
            }

            return node;
        }

        private ExpressionNode ParseComparison()
        {
            ExpressionNode node = ParseAdditive();
            while (IsOperator("=", "==", "!=", "<>", "<", ">", "<=", ">="))
            {
                string op = Current.Text;
                position++;
                node = new BinaryNode(op, node, ParseAdditive());
            }

            return node;
        }

        private ExpressionNode ParseAdditive()
        {
            ExpressionNode node = ParseMultiplicative();
            while (IsOperator("+", "-"))
            {
                string op = Current.Text;
                position++;
                node = new BinaryNode(op, node, ParseMultiplicative());
            }

            return node;
        }

        private ExpressionNode ParseMultiplicative()
        {
            ExpressionNode node = ParseUnary();
            while (IsOperator("*", "/", "%"))
            {
                string op = Current.Text;
                position++;
                node = new BinaryNode(op, node, ParseUnary());
            }

            return node;
        }

        private ExpressionNode ParseUnary()
        {
            if (IsOperator("-", "+", "!"))
            {
                string op = Current.Text;
                position++;
                return new UnaryNode(op, ParseUnary());
            }

            return ParsePrimary();
        }

        private ExpressionNode ParsePrimary()
        {
            Token token = Current;
            switch (token.Type)
            {
                case TokenType.Number:
                    position++;
                    return new NumberNode(token.Text);
                case TokenType.Text:
                    position++;
                    return new TextNode(token.Text);
                case TokenType.Name:
                    position++;
                    if (token.Text.Equals("true", StringComparison.OrdinalIgnoreCase))
                    {
                        return new BoolNode(true);
                    }

                    if (token.Text.Equals("false", StringComparison.OrdinalIgnoreCase))
                    {
                        return new BoolNode(false);
                    }

                    return new VariableNode(token.Text);
                case TokenType.LeftBracket:
                    position++;
                    ExpressionNode inside = ParseOr();
                    if (Current.Type != TokenType.RightBracket)
                    {
                        throw new ExpressionException("Missing \")\"");
                    }

                    position++;
                    return inside;
                case TokenType.End:
                    throw new ExpressionException("The expression ends too early");
                default:
                    throw new ExpressionException($"Unexpected \"{token.Text}\"");
            }
        }
    }
}
