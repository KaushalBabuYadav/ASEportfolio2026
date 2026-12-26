using BOOSE.Commands;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.BOOSEarchitecture
{
    /// <summary>
    /// Makes BOOSE command objects from their names (the Factory design pattern). The
    /// parser only asks for "a command called X" and does not need to know the command classes.
    /// To add commands, extend this class, override <see cref="CreateCommand"/> for the new
    /// names and call base.CreateCommand() for the rest.
    /// </summary>
    public class CommandFactory : ICommandFactory
    {
        /// <summary>
        /// Makes a command from its name. Case and surrounding spaces are ignored.
        /// </summary>
        /// <param name="commandType">The command word, e.g. "moveto".</param>
        /// <returns>A new, blank command object.</returns>
        /// <exception cref="FactoryException">Thrown if there is no such command.</exception>
        public virtual ICommand MakeCommand(string commandType)
        {
            string name = (commandType ?? string.Empty).Trim().ToLowerInvariant();
            Command command = CreateCommand(name)
                ?? throw new FactoryException($"No such command \"{(commandType ?? string.Empty).Trim()}\"");
            command.Name = name;
            return command;
        }

        /// <summary>
        /// Creates the command object for a lower-case command name.
        /// </summary>
        /// <param name="name">The command name in lower case.</param>
        /// <returns>The new command, or null if there is no such command.</returns>
        protected virtual Command? CreateCommand(string name)
        {
            switch (name)
            {
                case "moveto":
                    return new MoveTo();
                case "drawto":
                    return new DrawTo();
                case "circle":
                    return new Circle();
                case "rect":
                    return new Rect();
                case "pen":
                case "pencolour":
                    return new PenColour();
                case "write":
                    return new Write();
                case "int":
                    return new Int();
                case "real":
                    return new Real();
                case "=":
                    return new Assignment();
                case "array":
                    return new Commands.Array();
                case "poke":
                    return new Poke();
                case "peek":
                    return new Peek();
                case "boolean":
                    return new Commands.Boolean();
                case "if":
                    return new If();
                case "else":
                    return new Else();
                case "end":
                    return new End();
                case "while":
                    return new While();
                case "for":
                    return new For();
                case "method":
                    return new Method();
                case "call":
                    return new Call();
                default:
                    return null;
            }
        }
    }
}
