using System;
using System.Collections.Generic;
using System.Text;

namespace BrainfuckInterpreter.Tokens
{
    internal class IndexIncrementToken : Token
    {
        public IndexIncrementToken(Action action) : base(action)
        {

        }
    }
}
