using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Exceptions
{
    /// <summary>
    /// Exception that should be thrown by operations that fail on the Canvas.
    /// </summary>
    /// <seealso cref="BOOSEException" />
    public class CanvasException : BOOSEException
    {

        /// <summary>
        /// Creates a new CanvasException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public CanvasException(String msg) : base(msg)
        {

            
        }
    }
}
