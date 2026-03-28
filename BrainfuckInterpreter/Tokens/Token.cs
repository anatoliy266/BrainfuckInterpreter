using System;
using System.Collections.Generic;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace BrainfuckInterpreter.Tokens
{
    public abstract class Token
    {
        private Action _action;

        public Token(Action action)
        {
            _action = action;
        }
        public static implicit operator Action(Token token) => token._action;
    }

    public class SkipToken(Action action) : Token(action)
    {
    }
}
