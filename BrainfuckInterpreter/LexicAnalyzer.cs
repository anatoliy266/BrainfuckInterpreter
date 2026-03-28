using BrainfuckInterpreter.Tokens;

namespace BrainfuckInterpreter
{
    internal static class LexicAnalyzer
    {
        public static List<Token> Analyze(string context, InterpreterMemory interpreterMemory)
        {
            var actions = new List<Token>();
            for (int i = 0; i < context.Length; i++) { 
                var c = context[i];
                Token action = c switch
                {
                    '>' => new IndexIncrementToken(interpreterMemory.ActionIdxChange(true)),
                    '<' => new IndexDecrementToken(interpreterMemory.ActionIdxChange(false)),
                    '+' => new ValueIncrementToken(interpreterMemory.ActionValueChange(true)),
                    '-' => new ValueDecrementToken(interpreterMemory.ActionValueChange(false)),
                    '.' => new InputToken(interpreterMemory.ActionGetValue()),
                    ',' => new OutputToken(interpreterMemory.ActionSetValue()),
                    '[' => new CycleOpenToken(interpreterMemory.ActionCycleBegin(i)),
                    ']' => new CycleCloseToken(interpreterMemory.ActionCycleEnd(i)),
                    _ => new SkipToken(interpreterMemory.ActionSkip()),
                };
                actions.Add(action);
            }
            return actions;
        }
    }
}



//>	i++;	перейти к следующей ячейке
//<	i--;	перейти к предыдущей ячейке
//+	arr[i]++;	увеличить значение в текущей ячейке на 1
//-	arr[i]--;	уменьшить значение в текущей ячейке на 1
//.	putchar(arr[i]);	напечатать значение из текущей ячейки
//,	arr[i] = getchar();	ввести извне значение и сохранить в текущей ячейке
//[	while(arr[i]){	если значение текущей ячейки ноль, перейти вперёд по тексту программы на символ, следующий за соответствующей ] (с учётом вложенности)
//]	}	если значение текущей ячейки не ноль, перейти назад по тексту программы на символ [ (с учётом вложенности)>	i++;	перейти к следующей ячейке
//<	i--;	перейти к предыдущей ячейке
//+	arr[i]++;	увеличить значение в текущей ячейке на 1
//-	arr[i]--;	уменьшить значение в текущей ячейке на 1
//.	putchar(arr[i]);	напечатать значение из текущей ячейки
//,	arr[i] = getchar();	ввести извне значение и сохранить в текущей ячейке
//[	while(arr[i]){	если значение текущей ячейки ноль, перейти вперёд по тексту программы на символ, следующий за соответствующей ] (с учётом вложенности)
//]	}	если значение текущей ячейки не ноль, перейти назад по тексту программы на символ [ (с учётом вложенности)