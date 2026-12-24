using System.Globalization;
using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>
    /// A part of a parsed expression (the Interpreter design pattern: each kind of part
    /// knows how to work out its own value). For example, 2 * radius becomes a
    /// <see cref="BinaryNode"/> with a <see cref="NumberNode"/> on the left and a
    /// <see cref="VariableNode"/> on the right.
    /// </summary>
    public abstract class ExpressionNode
    {
        /// <summary>
        /// Works out the value of this part of the expression.
        /// </summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The value.</returns>
        public abstract BooseValue Evaluate(Func<string, BooseValue> lookup);

        /// <summary>
        /// Adds the names of all variables used in this part to the list.
        /// </summary>
        /// <param name="names">The list to add to.</param>
        public abstract void CollectVariables(List<string> names);
    }

    /// <summary>A number written in the expression, e.g. 50 or 15.5.</summary>
    public sealed class NumberNode : ExpressionNode
    {
        private readonly BooseValue value;

        /// <summary>
        /// Creates the node. Numbers with a decimal point are reals, others are ints.
        /// </summary>
        /// <param name="text">The number as written.</param>
        /// <exception cref="ExpressionException">Thrown if a whole number is too big for an int.</exception>
        public NumberNode(string text)
        {
            if (text.Contains('.'))
            {
                value = BooseValue.FromReal(double.Parse(text, CultureInfo.InvariantCulture));
            }
            else if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int i))
            {
                value = BooseValue.FromInt(i);
            }
            else
            {
                throw new ExpressionException($"{text} is too big for an int");
            }
        }

        /// <summary>Returns the number.</summary>
        /// <param name="lookup">Not used.</param>
        /// <returns>The number.</returns>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup) => value;

        /// <summary>A number uses no variables.</summary>
        /// <param name="names">Not changed.</param>
        public override void CollectVariables(List<string> names)
        {
        }
    }

    /// <summary>Text written in double quotes, e.g. "£".</summary>
    public sealed class TextNode : ExpressionNode
    {
        private readonly BooseValue value;

        /// <summary>Creates the node.</summary>
        /// <param name="text">The text without its quotes.</param>
        public TextNode(string text)
        {
            value = BooseValue.FromText(text);
        }

        /// <summary>Returns the text.</summary>
        /// <param name="lookup">Not used.</param>
        /// <returns>The text.</returns>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup) => value;

        /// <summary>Text uses no variables.</summary>
        /// <param name="names">Not changed.</param>
        public override void CollectVariables(List<string> names)
        {
        }
    }

    /// <summary>The words true and false.</summary>
    public sealed class BoolNode : ExpressionNode
    {
        private readonly BooseValue value;

        /// <summary>Creates the node.</summary>
        /// <param name="value">True or false.</param>
        public BoolNode(bool value)
        {
            this.value = BooseValue.FromBool(value);
        }

        /// <summary>Returns true or false.</summary>
        /// <param name="lookup">Not used.</param>
        /// <returns>The value.</returns>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup) => value;

        /// <summary>true and false use no variables.</summary>
        /// <param name="names">Not changed.</param>
        public override void CollectVariables(List<string> names)
        {
        }
    }

    /// <summary>A variable name, e.g. radius.</summary>
    public sealed class VariableNode : ExpressionNode
    {
        /// <summary>Creates the node.</summary>
        /// <param name="name">The variable name.</param>
        public VariableNode(string name)
        {
            Name = name;
        }

        /// <summary>The variable name.</summary>
        public string Name { get; }

        /// <summary>Gets the variable's current value.</summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The value.</returns>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup) => lookup(Name);

        /// <summary>Adds this variable's name.</summary>
        /// <param name="names">The list to add to.</param>
        public override void CollectVariables(List<string> names) => names.Add(Name);
    }

    /// <summary>An operator with one value after it: -x or !x.</summary>
    public sealed class UnaryNode : ExpressionNode
    {
        private readonly string op;
        private readonly ExpressionNode operand;

        /// <summary>Creates the node.</summary>
        /// <param name="op">The operator: -, + or !.</param>
        /// <param name="operand">The value it applies to.</param>
        public UnaryNode(string op, ExpressionNode operand)
        {
            this.op = op;
            this.operand = operand;
        }

        /// <summary>Works out -x, +x or !x.</summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is the wrong kind.</exception>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup)
        {
            BooseValue v = operand.Evaluate(lookup);
            switch (op)
            {
                case "!":
                    return BooseValue.FromBool(!v.AsBool());
                case "+":
                    v.AsReal();
                    return v;
                default:
                    return v.Kind == ValueKind.Int
                        ? BooseValue.FromInt(checked(-v.AsInt()))
                        : BooseValue.FromReal(-v.AsReal());
            }
        }

        /// <summary>Adds the variables used by the operand.</summary>
        /// <param name="names">The list to add to.</param>
        public override void CollectVariables(List<string> names) => operand.CollectVariables(names);
    }

    /// <summary>
    /// An operator between two values, e.g. 2 * radius, "£" + y, x &lt; 10, a &amp;&amp; b.
    /// </summary>
    public sealed class BinaryNode : ExpressionNode
    {
        private readonly string op;
        private readonly ExpressionNode left;
        private readonly ExpressionNode right;

        /// <summary>Creates the node.</summary>
        /// <param name="op">The operator.</param>
        /// <param name="left">The value on the left.</param>
        /// <param name="right">The value on the right.</param>
        public BinaryNode(string op, ExpressionNode left, ExpressionNode right)
        {
            this.op = op;
            this.left = left;
            this.right = right;
        }

        /// <summary>
        /// Works out the result. Rules: + with text joins text ("£" + 99.99 is "£99.99");
        /// int with int gives an int (7 / 2 is 3); anything with a real gives a real;
        /// comparisons give true/false; dividing by zero is an error.
        /// </summary>
        /// <param name="lookup">Gives the value of a variable from its name.</param>
        /// <returns>The result.</returns>
        /// <exception cref="ExpressionException">Thrown for division by zero, an int that becomes too big, or values of the wrong kind.</exception>
        public override BooseValue Evaluate(Func<string, BooseValue> lookup)
        {
            if (op == "&&")
            {
                return BooseValue.FromBool(left.Evaluate(lookup).AsBool() && right.Evaluate(lookup).AsBool());
            }

            if (op == "||")
            {
                return BooseValue.FromBool(left.Evaluate(lookup).AsBool() || right.Evaluate(lookup).AsBool());
            }

            BooseValue a = left.Evaluate(lookup);
            BooseValue b = right.Evaluate(lookup);

            if (op == "+" && (a.Kind == ValueKind.Text || b.Kind == ValueKind.Text))
            {
                return BooseValue.FromText(a.ToString() + b.ToString());
            }

            switch (op)
            {
                case "=":
                case "==":
                    return BooseValue.FromBool(AreEqual(a, b));
                case "!=":
                case "<>":
                    return BooseValue.FromBool(!AreEqual(a, b));
                case "<":
                    return BooseValue.FromBool(a.AsReal() < b.AsReal());
                case ">":
                    return BooseValue.FromBool(a.AsReal() > b.AsReal());
                case "<=":
                    return BooseValue.FromBool(a.AsReal() <= b.AsReal());
                case ">=":
                    return BooseValue.FromBool(a.AsReal() >= b.AsReal());
            }

            if (a.Kind == ValueKind.Int && b.Kind == ValueKind.Int)
            {
                return BooseValue.FromInt(IntArithmetic(a.AsInt(), b.AsInt()));
            }

            return BooseValue.FromReal(RealArithmetic(a.AsReal(), b.AsReal()));
        }

        /// <summary>Adds the variables used on both sides.</summary>
        /// <param name="names">The list to add to.</param>
        public override void CollectVariables(List<string> names)
        {
            left.CollectVariables(names);
            right.CollectVariables(names);
        }

        private int IntArithmetic(int a, int b)
        {
            try
            {
                switch (op)
                {
                    case "+": return checked(a + b);
                    case "-": return checked(a - b);
                    case "*": return checked(a * b);
                    case "/":
                        if (b == 0)
                        {
                            throw new ExpressionException("Division by zero");
                        }

                        return a / b;
                    case "%":
                        if (b == 0)
                        {
                            throw new ExpressionException("Division by zero");
                        }

                        return a % b;
                    default:
                        throw new ExpressionException($"Unknown operator {op}");
                }
            }
            catch (OverflowException)
            {
                throw new ExpressionException($"The result of {a} {op} {b} is too big for an int");
            }
        }

        private double RealArithmetic(double a, double b)
        {
            switch (op)
            {
                case "+": return a + b;
                case "-": return a - b;
                case "*": return a * b;
                case "/":
                    if (b == 0)
                    {
                        throw new ExpressionException("Division by zero");
                    }

                    return a / b;
                case "%":
                    if (b == 0)
                    {
                        throw new ExpressionException("Division by zero");
                    }

                    return a % b;
                default:
                    throw new ExpressionException($"Unknown operator {op}");
            }
        }

        private static bool AreEqual(BooseValue a, BooseValue b)
        {
            if (a.IsNumber && b.IsNumber)
            {
                return a.AsReal() == b.AsReal();
            }

            return a.Kind == b.Kind && a.ToString() == b.ToString();
        }
    }
}
