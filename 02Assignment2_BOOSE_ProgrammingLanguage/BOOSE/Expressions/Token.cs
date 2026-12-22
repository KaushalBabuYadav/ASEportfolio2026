using System.Globalization;
using System.Text;
using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>The kinds of token in a BOOSE expression.</summary>
    public enum TokenType
    {
        /// <summary>A number such as 50 or 15.5.</summary>
        Number,

        /// <summary>Text in double quotes, such as "£".</summary>
        Text,

        /// <summary>A variable name such as radius.</summary>
        Name,

        /// <summary>An operator such as + or &lt;=.</summary>
        Operator,

        /// <summary>An opening bracket.</summary>
        LeftBracket,

        /// <summary>A closing bracket.</summary>
        RightBracket,

        /// <summary>The end of the expression.</summary>
        End
    }

    /// <summary>
    /// One piece of an expression: a number, some text, a name, an operator or a bracket.
    /// </summary>
    /// <param name="Type">What kind of token it is.</param>
    /// <param name="Text">The characters of the token as written.</param>
    public readonly record struct Token(TokenType Type, string Text);

    /// <summary>
    /// Splits an expression such as 2*pi*radius into tokens: 2, *, pi, *, radius.
    /// </summary>
    public static class Tokenizer
    {
        private static readonly string[] TwoCharOperators = { "<=", ">=", "==", "!=", "<>", "&&", "||" };
        private const string OneCharOperators = "+-*/%<>=!";

        /// <summary>
        /// Splits the expression into tokens, ending with an <see cref="TokenType.End"/> token.
        /// </summary>
        /// <param name="expression">The expression, e.g. "\"£\" + y".</param>
        /// <returns>The tokens.</returns>
        /// <exception cref="ExpressionException">Thrown for a character that cannot be used, or text with no closing quote.</exception>
        public static List<Token> Tokenize(string expression)
        {
            var tokens = new List<Token>();
            string s = expression ?? string.Empty;
            int i = 0;

            while (i < s.Length)
            {
                char c = s[i];

                if (char.IsWhiteSpace(c))
                {
                    i++;
                }
                else if (char.IsDigit(c) || (c == '.' && i + 1 < s.Length && char.IsDigit(s[i + 1])))
                {
                    int start = i;
                    while (i < s.Length && (char.IsDigit(s[i]) || s[i] == '.'))
                    {
                        i++;
                    }

                    string number = s.Substring(start, i - start);
                    if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                    {
                        throw new ExpressionException($"\"{number}\" is not a valid number");
                    }

                    tokens.Add(new Token(TokenType.Number, number));
                }
                else if (char.IsLetter(c) || c == '_')
                {
                    int start = i;
                    while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '_'))
                    {
                        i++;
                    }

                    tokens.Add(new Token(TokenType.Name, s.Substring(start, i - start)));
                }
                else if (c == '"')
                {
                    int end = s.IndexOf('"', i + 1);
                    if (end < 0)
                    {
                        throw new ExpressionException("Text is missing its closing \"");
                    }

                    tokens.Add(new Token(TokenType.Text, s.Substring(i + 1, end - i - 1)));
                    i = end + 1;
                }
                else if (c == '(')
                {
                    tokens.Add(new Token(TokenType.LeftBracket, "("));
                    i++;
                }
                else if (c == ')')
                {
                    tokens.Add(new Token(TokenType.RightBracket, ")"));
                    i++;
                }
                else
                {
                    string? two = i + 1 < s.Length ? s.Substring(i, 2) : null;
                    if (two != null && TwoCharOperators.Contains(two))
                    {
                        tokens.Add(new Token(TokenType.Operator, two));
                        i += 2;
                    }
                    else if (OneCharOperators.Contains(c))
                    {
                        tokens.Add(new Token(TokenType.Operator, c.ToString()));
                        i++;
                    }
                    else
                    {
                        throw new ExpressionException($"The character '{c}' cannot be used in an expression");
                    }
                }
            }

            tokens.Add(new Token(TokenType.End, string.Empty));
            return tokens;
        }
    }
}
