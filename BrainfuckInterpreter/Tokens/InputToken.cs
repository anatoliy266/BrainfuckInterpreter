using System;
using System.Collections.Generic;
using System.Text;

namespace BrainfuckInterpreter.Tokens
{
    internal class InputToken : Token
    {
        public InputToken(Action action) : base(action)
        {
        }
    }
}
