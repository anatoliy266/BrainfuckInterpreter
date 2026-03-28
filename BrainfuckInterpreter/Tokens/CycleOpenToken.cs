using System;
using System.Collections.Generic;
using System.Text;

namespace BrainfuckInterpreter.Tokens
{
    internal class CycleOpenToken : Token
    {
        public bool Open {  get; set; }
        public CycleOpenToken(Action action) : base(action)
        {

        }
    }
}
