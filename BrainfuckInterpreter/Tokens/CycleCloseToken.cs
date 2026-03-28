using System;
using System.Collections.Generic;
using System.Text;

namespace BrainfuckInterpreter.Tokens
{
    internal class CycleCloseToken : Token
    {
        public CycleCloseToken(Action action) : base(action)
        {
        }
    }
}
