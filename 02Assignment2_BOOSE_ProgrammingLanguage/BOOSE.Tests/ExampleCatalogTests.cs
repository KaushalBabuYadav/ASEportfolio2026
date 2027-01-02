using BOOSE.BOOSEarchitecture;

namespace BOOSE.Tests
{
    /// <summary>
    /// Unit tests for <see cref="ExampleCatalog"/>, which the web version uses to list and load example programs.
    /// Each test builds its own folder of example files in the temporary folder.
    /// </summary>
    [TestClass]
    public sealed class ExampleCatalogTests
    {
        private string root = string.Empty;

        /// <summary>
        /// Makes a new folder with two feature folders, two .boose files, a file that is not .boose,
        /// a .boose file at the top level (not in a feature folder) and a secret file next to the folder.
        /// </summary>
        [TestInitialize]
        public void MakeExampleFolder()
        {
            string parent = Path.Combine(Path.GetTempPath(), "boose-examples-" + Guid.NewGuid().ToString("N"));
            root = Path.Combine(parent, "ExamplePrograms");
            Directory.CreateDirectory(Path.Combine(root, "2Variables"));
            Directory.CreateDirectory(Path.Combine(root, "1BasicDrawing"));
            File.WriteAllText(Path.Combine(root, "2Variables", "ints.boose"), "int x = 1");
            File.WriteAllText(Path.Combine(root, "1BasicDrawing", "circle.boose"), "circle 50");
            File.WriteAllText(Path.Combine(root, "1BasicDrawing", "notes.txt"), "not a program");
            File.WriteAllText(Path.Combine(root, "top.boose"), "circle 1");
            File.WriteAllText(Path.Combine(parent, "secret.boose"), "secret");
        }

        /// <summary>
        /// Deletes the test folder.
        /// </summary>
        [TestCleanup]
        public void DeleteExampleFolder()
        {
            Directory.Delete(Path.GetDirectoryName(root)!, true);
        }

        /// <summary>
        /// Only .boose files inside feature folders are listed, sorted by folder and name.
        /// </summary>
        [TestMethod]
        public void List_FindsBooseFilesInFeatureFolders_Sorted()
        {
            IReadOnlyList<ExampleProgram> list = new ExampleCatalog(root).List();

            Assert.AreEqual("1BasicDrawing/circle.boose|2Variables/ints.boose", string.Join("|", list.Select(e => e.Path)));
            Assert.AreEqual("1BasicDrawing", list[0].Folder);
            Assert.AreEqual("circle.boose", list[0].Name);
        }

        /// <summary>
        /// A listed example can be read.
        /// </summary>
        [TestMethod]
        public void Read_ListedExample_ReturnsItsText()
        {
            Assert.AreEqual("circle 50", new ExampleCatalog(root).Read("1BasicDrawing/circle.boose"));
        }

        /// <summary>
        /// Anything that is not in the list gives null: unknown names, files that are not .boose,
        /// and paths that try to leave the folder.
        /// </summary>
        [TestMethod]
        public void Read_PathNotInList_ReturnsNull()
        {
            var catalog = new ExampleCatalog(root);

            Assert.IsNull(catalog.Read("1BasicDrawing/missing.boose"));
            Assert.IsNull(catalog.Read("1BasicDrawing/notes.txt"));
            Assert.IsNull(catalog.Read("top.boose"));
            Assert.IsNull(catalog.Read("../secret.boose"));
            Assert.IsNull(catalog.Read("1BasicDrawing/../../secret.boose"));
            Assert.IsNull(catalog.Read(null));
        }

        /// <summary>
        /// A folder that does not exist gives an empty list instead of an error.
        /// </summary>
        [TestMethod]
        public void List_MissingFolder_IsEmpty()
        {
            Assert.IsEmpty(new ExampleCatalog(Path.Combine(root, "nothing-here")).List());
        }
    }
}
