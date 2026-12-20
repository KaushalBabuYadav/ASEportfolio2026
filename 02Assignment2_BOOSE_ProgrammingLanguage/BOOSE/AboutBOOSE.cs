namespace BOOSE
{
    /// <summary>
    /// Information about this implementation of the BOOSE compiler and runtime.
    /// </summary>
    public static class AboutBOOSE
    {
        /// <summary>
        /// The author of this BOOSE implementation.
        /// </summary>
        public const string Author = "Kaushal Babu Yadav";

        /// <summary>
        /// The version of this BOOSE implementation.
        /// </summary>
        public const string Version = "0.1";

        /// <summary>
        /// Returns a one-line description of this BOOSE implementation.
        /// </summary>
        /// <returns>The name, version and author, e.g. "BOOSE compiler and runtime v0.1 by Kaushal Babu Yadav".</returns>
        public static string About()
        {
            return $"BOOSE compiler and runtime v{Version} by {Author}";
        }
    }
}
