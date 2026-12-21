using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BOOSE.Exceptions
{
    /// <summary>
    /// Exception genereted by the a CommandFactory. It represents a command not being part of BOOSE.
    /// </summary>
    public class FactoryException : BOOSEException
    {
        /// <summary>
        /// Creates a new FactoryException with a message describing the problem.
        /// </summary>
        /// <param name="msg">Message describing the problem.</param>
        public FactoryException(String msg) : base(msg)
        {


        }
    }
}