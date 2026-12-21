namespace BOOSE.Drawing
{
    /// <summary>
    /// A colour made of red, green and blue parts, each from 0 to 255.
    /// </summary>
    /// <param name="Red">Red part (0-255).</param>
    /// <param name="Green">Green part (0-255).</param>
    /// <param name="Blue">Blue part (0-255).</param>
    public readonly record struct Colour(int Red, int Green, int Blue)
    {
        /// <summary>Black (0,0,0), the default pen colour.</summary>
        public static readonly Colour Black = new(0, 0, 0);

        /// <summary>Mid grey (128,128,128), the default background colour.</summary>
        public static readonly Colour Grey = new(128, 128, 128);

        /// <summary>
        /// Returns true if every part is between 0 and 255.
        /// </summary>
        /// <param name="red">Red part.</param>
        /// <param name="green">Green part.</param>
        /// <param name="blue">Blue part.</param>
        /// <returns>True if all three parts are valid.</returns>
        public static bool IsValid(int red, int green, int blue)
        {
            return InRange(red) && InRange(green) && InRange(blue);
        }

        private static bool InRange(int value)
        {
            return value >= 0 && value <= 255;
        }
    }
}
