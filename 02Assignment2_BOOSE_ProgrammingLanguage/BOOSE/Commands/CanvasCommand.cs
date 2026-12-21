using BOOSE.BOOSEarchitecture;
using BOOSE.Exceptions;
using BOOSE.Interfaces;

namespace BOOSE.Commands
{
    /// <summary>
    /// Abstract base class for commands that draw on a canvas. The canvas is taken from
    /// the <see cref="StoredProgram"/> when the command is set up.
    /// </summary>
    public abstract class CanvasCommand : Command
    {
        /// <summary>The canvas this command draws on.</summary>
        protected ICanvas? canvas;

        /// <summary>
        /// Blank constructor for the factory; the canvas comes from the program in <see cref="Set"/>.
        /// </summary>
        protected CanvasCommand()
        {
        }

        /// <summary>
        /// Creates a command that draws on the given canvas.
        /// </summary>
        /// <param name="c">The canvas to draw on.</param>
        protected CanvasCommand(ICanvas c)
        {
            canvas = c;
        }

        /// <summary>The canvas this command draws on.</summary>
        /// <exception cref="CanvasException">Thrown if no canvas has been set.</exception>
        public ICanvas Canvas
        {
            get => canvas ?? throw new CanvasException($"{Name} has no canvas to draw on");
            set => canvas = value;
        }

        /// <summary>
        /// Connects the command to its program and uses the program's canvas
        /// (unless a canvas was given to the constructor).
        /// </summary>
        /// <param name="Program">The program this command belongs to.</param>
        /// <param name="Params">The text after the command word.</param>
        public override void Set(StoredProgram Program, string Params)
        {
            base.Set(Program, Params);
            canvas ??= Program.Canvas;
        }
    }
}
