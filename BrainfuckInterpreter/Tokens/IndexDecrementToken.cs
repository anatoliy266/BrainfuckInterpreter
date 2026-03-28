using System;
using System.Collections.Generic;
using System.Text;

namespace BrainfuckInterpreter.Tokens
{
    internal class IndexDecrementToken : Token
    {
        public IndexDecrementToken(Action action) : base(action)
        {
        }
    }
}
