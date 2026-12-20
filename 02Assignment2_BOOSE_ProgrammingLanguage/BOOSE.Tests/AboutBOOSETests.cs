namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="AboutBOOSE"/>. These check that the test project
    /// is set up correctly and can see the BOOSE library.
    /// </summary>
    [TestClass]
    public sealed class AboutBOOSETests
    {
        /// <summary>
        /// About() should contain the author's name and the version number.
        /// </summary>
        [TestMethod]
        public void About_ContainsAuthorAndVersion()
        {
            string text = AboutBOOSE.About();

            Assert.Contains(AboutBOOSE.Author, text);
            Assert.Contains(AboutBOOSE.Version, text);
        }
    }
}
