using System;
using System.Collections.Generic;
using System.Text;

namespace BrainfuckInterpreter.Tokens
{
    internal class ValueDecrementToken : Token
    {
        public ValueDecrementToken(Action action) : base(action)
        {
        }
    }
}
