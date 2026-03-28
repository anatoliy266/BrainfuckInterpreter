using System;
using System.Collections.Generic;
using System.Text;

namespace BrainfuckInterpreter.Tokens
{
    internal class ValueIncrementToken : Token
    {
        public ValueIncrementToken(Action action) : base(action)
        {
        }
    }
}
