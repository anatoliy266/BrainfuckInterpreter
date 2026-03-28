using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;

namespace BrainfuckInterpreter
{
    public class InterpreterMemory
    {
        private char[] _memo;
        private int _idx = 0;
        //private int _instrIdx = 0;

        Stack<int> openCycles = new Stack<int>();
        private Dictionary<int, int> jumps = new Dictionary<int, int>();

        public InterpreterMemory(int memoLength = 30001)
        {
            Console.WriteLine();
            _memo = new char[memoLength];
        }

        public int InstructionIdx { get; private set; } = 0;

        public Action ActionIdxChange(bool val)
        {
            return () => { InstructionIdx++; _idx = (val ? _idx + 1 : _idx - 1 + 30001) % 30001; };
        }

        public Action ActionValueChange(bool val)
        {
            return () => { InstructionIdx++; _memo[_idx] = (char)((_memo[_idx] + (val ? 1 : -1)) & 0xFF); };
        }

        internal Action ActionCycleBegin(int idx)
        {
            openCycles.Push(idx);
            //если значение текущей ячейки ноль, перейти вперёд по тексту программы на символ, следующий за соответствующей ] 
            var action = () =>
            {

                if (_memo[_idx] == 0)
                {
                    InstructionIdx = jumps[idx];//ии предлагает +1
                }
                else
                {
                    InstructionIdx++;
                }
            };
            return action;
        }

        internal Action ActionCycleEnd(int idx)
        {

            var prevIdx = openCycles.Pop();
            jumps[prevIdx] = idx;
            jumps[idx] = prevIdx;
            var action = () =>
            {
                InstructionIdx++;
                if (_memo[_idx] != 0)
                {
                    InstructionIdx = prevIdx;//ии предлагает +1
                }

            };
            return action;
        }

        internal Action ActionGetValue()
        {
            return () => { InstructionIdx++; Console.Write((char)_memo[_idx]); };
        }

        internal Action ActionSetValue()
        {
            return () => { InstructionIdx++; _memo[_idx] = (char)Console.Read(); };
        }

        internal Action ActionSkip()
        {
            return () => { InstructionIdx++; };
        }
    }
}
