namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// One example program found by an <see cref="ExampleCatalog"/>.
    /// </summary>
    /// <param name="Folder">The folder it is in, e.g. "3IfsAndLoops".</param>
    /// <param name="Name">The file name, e.g. "3unrestrictedFors.boose".</param>
    public sealed record ExampleProgram(string Folder, string Name)
    {
        /// <summary>The path used to ask for the program, e.g. "3IfsAndLoops/3unrestrictedFors.boose".</summary>
        public string Path => Folder + "/" + Name;
    }

    /// <summary>
    /// Finds the example .boose programs in a folder (one sub-folder per feature, like
    /// ExamplePrograms) and reads them. Only files that are in the list can be read, so a
    /// request such as "../../secret.txt" cannot read any other file on the computer.
    /// </summary>
    public sealed class ExampleCatalog
    {
        private readonly string root;

        /// <summary>
        /// Creates a catalogue for a folder.
        /// </summary>
        /// <param name="rootFolder">The folder that holds the example sub-folders.</param>
        public ExampleCatalog(string rootFolder)
        {
            root = System.IO.Path.GetFullPath(rootFolder);
        }

        /// <summary>
        /// Lists every .boose file one level down (folder/file), sorted by folder and then by name.
        /// Returns an empty list if the folder does not exist.
        /// </summary>
        /// <returns>The example programs.</returns>
        public IReadOnlyList<ExampleProgram> List()
        {
            if (!Directory.Exists(root))
            {
                return System.Array.Empty<ExampleProgram>();
            }

            return Directory.GetDirectories(root)
                .SelectMany(folder => Directory.GetFiles(folder, "*.boose")
                    .Select(file => new ExampleProgram(System.IO.Path.GetFileName(folder), System.IO.Path.GetFileName(file))))
                .OrderBy(e => e.Folder, StringComparer.Ordinal)
                .ThenBy(e => e.Name, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>
        /// Reads an example program, if the path is one of the programs in <see cref="List"/>.
        /// </summary>
        /// <param name="path">The path, e.g. "3IfsAndLoops/3unrestrictedFors.boose".</param>
        /// <returns>The program text, or null if there is no such example.</returns>
        public string? Read(string? path)
        {
            ExampleProgram? example = List().FirstOrDefault(e => e.Path == path);
            return example == null ? null : File.ReadAllText(System.IO.Path.Combine(root, example.Folder, example.Name));
        }
    }
}
