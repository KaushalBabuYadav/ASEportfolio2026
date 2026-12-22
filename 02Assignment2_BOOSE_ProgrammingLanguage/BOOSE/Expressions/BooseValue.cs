using System.Globalization;
using BOOSE.Exceptions;

namespace BOOSE.Expressions
{
    /// <summary>The kinds of value a BOOSE expression can produce.</summary>
    public enum ValueKind
    {
        /// <summary>A whole number (int).</summary>
        Int,

        /// <summary>A number with a decimal part (real).</summary>
        Real,

        /// <summary>Text, e.g. "£".</summary>
        Text,

        /// <summary>true or false, from a comparison such as x &lt; 10.</summary>
        Bool
    }

    /// <summary>
    /// The result of working out a BOOSE expression: an int, a real, some text or true/false.
    /// </summary>
    public readonly struct BooseValue : IEquatable<BooseValue>
    {
        private readonly int intValue;
        private readonly double realValue;
        private readonly string? textValue;
        private readonly bool boolValue;

        private BooseValue(ValueKind kind, int i, double d, string? s, bool b)
        {
            Kind = kind;
            intValue = i;
            realValue = d;
            textValue = s;
            boolValue = b;
        }

        /// <summary>What kind of value this is.</summary>
        public ValueKind Kind { get; }

        /// <summary>True for an int or a real.</summary>
        public bool IsNumber => Kind == ValueKind.Int || Kind == ValueKind.Real;

        /// <summary>Makes an int value.</summary>
        /// <param name="value">The whole number.</param>
        /// <returns>The value.</returns>
        public static BooseValue FromInt(int value) => new BooseValue(ValueKind.Int, value, 0, null, false);

        /// <summary>Makes a real value.</summary>
        /// <param name="value">The number.</param>
        /// <returns>The value.</returns>
        public static BooseValue FromReal(double value) => new BooseValue(ValueKind.Real, 0, value, null, false);

        /// <summary>Makes a text value.</summary>
        /// <param name="value">The text.</param>
        /// <returns>The value.</returns>
        public static BooseValue FromText(string value) => new BooseValue(ValueKind.Text, 0, 0, value ?? string.Empty, false);

        /// <summary>Makes a true/false value.</summary>
        /// <param name="value">true or false.</param>
        /// <returns>The value.</returns>
        public static BooseValue FromBool(bool value) => new BooseValue(ValueKind.Bool, 0, 0, null, value);

        /// <summary>
        /// Converts a stored variable value (an int or a double) into a BooseValue.
        /// </summary>
        /// <param name="value">The stored value.</param>
        /// <returns>The BooseValue.</returns>
        /// <exception cref="ExpressionException">Thrown for any other type.</exception>
        public static BooseValue FromObject(object? value)
        {
            return value switch
            {
                int i => FromInt(i),
                double d => FromReal(d),
                string s => FromText(s),
                bool b => FromBool(b),
                _ => throw new ExpressionException($"A value of type {value?.GetType().Name ?? "null"} cannot be used in an expression")
            };
        }

        /// <summary>
        /// The value as a double. Works for ints and reals.
        /// </summary>
        /// <returns>The number.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is not a number.</exception>
        public double AsReal()
        {
            return Kind switch
            {
                ValueKind.Int => intValue,
                ValueKind.Real => realValue,
                _ => throw new ExpressionException($"{Describe()} is not a number")
            };
        }

        /// <summary>
        /// The value as a whole number. A real is cut down to its whole part (7.9 becomes 7).
        /// </summary>
        /// <returns>The whole number.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is not a number or is too big for an int.</exception>
        public int AsInt()
        {
            if (Kind == ValueKind.Int)
            {
                return intValue;
            }

            double d = AsReal();
            if (double.IsNaN(d) || d > int.MaxValue || d < int.MinValue)
            {
                throw new ExpressionException($"{Describe()} is too big for an int");
            }

            return (int)d;
        }

        /// <summary>
        /// The value as true/false.
        /// </summary>
        /// <returns>The boolean.</returns>
        /// <exception cref="ExpressionException">Thrown if the value is not true/false.</exception>
        public bool AsBool()
        {
            if (Kind != ValueKind.Bool)
            {
                throw new ExpressionException($"{Describe()} is not true or false");
            }

            return boolValue;
        }

        /// <summary>
        /// The value as BOOSE shows it: ints as they are (50), reals always with a decimal
        /// point and at most 10 decimal places (155.0, 174.044086), text as it is, and true/false.
        /// </summary>
        /// <returns>The text form.</returns>
        public override string ToString()
        {
            return Kind switch
            {
                ValueKind.Int => intValue.ToString(CultureInfo.InvariantCulture),
                ValueKind.Real => FormatReal(realValue),
                ValueKind.Text => textValue ?? string.Empty,
                _ => boolValue ? "true" : "false"
            };
        }

        /// <summary>
        /// Formats a real so that it always has a decimal point, e.g. 155 → "155.0", 99.99 → "99.99".
        /// </summary>
        /// <param name="value">The number.</param>
        /// <returns>The formatted number.</returns>
        public static string FormatReal(double value)
        {
            return value.ToString("0.0#########", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Checks whether two values are the same kind and the same value.
        /// </summary>
        /// <param name="other">The other value.</param>
        /// <returns>True if they are equal.</returns>
        public bool Equals(BooseValue other)
        {
            return Kind == other.Kind && ToString() == other.ToString();
        }

        /// <summary>
        /// Checks whether an object is an equal BooseValue.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns>True if equal.</returns>
        public override bool Equals(object? obj) => obj is BooseValue other && Equals(other);

        /// <summary>
        /// Hash code based on the kind and the text form.
        /// </summary>
        /// <returns>The hash code.</returns>
        public override int GetHashCode() => HashCode.Combine(Kind, ToString());

        /// <summary>Describes the value for error messages, e.g. "the text \"£\"".</summary>
        /// <returns>The description.</returns>
        private string Describe()
        {
            return Kind == ValueKind.Text ? $"the text \"{textValue}\"" : $"the value {ToString()}";
        }
    }
}
