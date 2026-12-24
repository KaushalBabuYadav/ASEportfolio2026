using System.Text.RegularExpressions;
using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Turns BOOSE program text into a <see cref="StoredProgram"/>. Each line is split into
    /// a command word and a parameter list, the <see cref="ICommandFactory"/> makes the
    /// command object, and the command's Compile() checks its parameters and adds it to
    /// the program. Syntax errors from every line are collected, so the user sees them all at once.
    /// </summary>
    public class Parser : IParser
    {
        /// <summary>
        /// Matches an assignment line such as "width = 2*radius": a name, then "=" (but not "==").
        /// </summary>
        private static readonly Regex AssignmentPattern = new Regex(@"^[A-Za-z_]\w*\s*=(?!=)", RegexOptions.Compiled);

        private readonly ICommandFactory factory;
        private readonly StoredProgram program;
        private readonly List<string> errors = new List<string>();

        /// <summary>
        /// Creates a parser that uses the given factory and adds commands to the given program.
        /// </summary>
        /// <param name="Factory">The factory that makes command objects.</param>
        /// <param name="Program">The program to add the commands to.</param>
        /// <exception cref="ArgumentNullException">Thrown if either argument is null.</exception>
        public Parser(ICommandFactory Factory, StoredProgram Program)
        {
            factory = Factory ?? throw new ArgumentNullException(nameof(Factory));
            program = Program ?? throw new ArgumentNullException(nameof(Program));
        }

        /// <summary>The line being parsed (1 for the first line).</summary>
        public int CurrentLine { get; private set; }

        /// <summary>Syntax errors found by the last call to <see cref="ParseProgram"/>.</summary>
        public IReadOnlyList<string> Errors => errors;

        /// <summary>
        /// Parses one line, e.g. "moveto 100,150": makes the command, sets it up and compiles it
        /// (which adds it to the program). A line such as "width = 2*radius" is an assignment:
        /// the factory is asked for the command "=" and given the whole line.
        /// </summary>
        /// <param name="Line">One line of a BOOSE program.</param>
        /// <returns>The new command.</returns>
        /// <exception cref="ParserException">Thrown if the line is empty.</exception>
        /// <exception cref="FactoryException">Thrown if the command word is not a BOOSE command.</exception>
        /// <exception cref="CommandException">Thrown if the parameters are wrong.</exception>
        public virtual ICommand ParseCommand(string Line)
        {
            string line = CleanLine(Line);
            if (line.Length == 0)
            {
                throw new ParserException("Empty line: there is no command to parse");
            }

            string commandWord;
            string parameterList;
            if (AssignmentPattern.IsMatch(line))
            {
                commandWord = "=";
                parameterList = line;
            }
            else
            {
                int split = line.IndexOfAny(new[] { ' ', '\t' });
                commandWord = split < 0 ? line : line.Substring(0, split);
                parameterList = split < 0 ? string.Empty : line.Substring(split + 1).Trim();
            }

            ICommand command = factory.MakeCommand(commandWord);
            if (command is Command c)
            {
                c.LineNumber = CurrentLine;
            }

            command.Set(program, parameterList);
            command.Compile();
            return command;
        }

        /// <summary>
        /// Parses a whole program, one line at a time. Blank lines and comment lines
        /// (starting with *) are skipped.
        /// </summary>
        /// <param name="program">The program text, with lines separated by new lines.</param>
        /// <exception cref="ParserException">Thrown after the last line if any line had a syntax error
        /// or an if, while or for has no end; the message lists every error with its line number, one per line.</exception>
        public virtual void ParseProgram(string program)
        {
            errors.Clear();
            string[] lines = (program ?? string.Empty).Replace("\r\n", "\n").Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                CurrentLine = i + 1;
                string line = CleanLine(lines[i]);
                if (line.Length == 0 || line.StartsWith('*'))
                {
                    continue;
                }

                try
                {
                    ParseCommand(line);
                }
                catch (BOOSEException e)
                {
                    errors.Add($"Line {CurrentLine}: {e.Message}");
                }
            }

            foreach (ConditionalCommand block in this.program.OpenBlocks)
            {
                errors.Add($"Line {block.OpeningLine}: This {block.BlockType} has no \"end {block.BlockType}\"");
            }

            if (errors.Count > 0)
            {
                throw new ParserException(string.Join("\n", errors));
            }
        }

        /// <summary>
        /// Removes spaces, tabs and the invisible byte-order mark that some files start with.
        /// </summary>
        /// <param name="line">The raw line.</param>
        /// <returns>The cleaned line.</returns>
        private static string CleanLine(string line)
        {
            return (line ?? string.Empty).Replace("\uFEFF", string.Empty).Trim();
        }
    }
}
