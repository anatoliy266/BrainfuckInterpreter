using System;
using System.Collections.Generic;
using System.Text;

namespace BrainfuckInterpreter.Tokens
{
    internal class OutputToken : Token
    {
        public OutputToken(Action action) : base(action)
        {
        }
    }
}
