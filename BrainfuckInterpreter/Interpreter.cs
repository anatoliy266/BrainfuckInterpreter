using System;
using System.Collections.Generic;
using System.Text;

namespace BrainfuckInterpreter
{
    public class Interpreter
    {
        public InterpreterMemory InterpreterMemory { get; set; } = new InterpreterMemory();
        public string Context { get; set; } = string.Empty;
        public void SetContext(string context)
        {
            Context = context;
        }
        public void Interpret()
        {
            var actions = LexicAnalyzer.Analyze(Context, InterpreterMemory);
            while (InterpreterMemory.InstructionIdx < actions.Count)
            {
                Action action = actions[InterpreterMemory.InstructionIdx];
                action();
            }
        }
    }
}
