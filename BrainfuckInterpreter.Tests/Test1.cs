using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Text;
using BrainfuckInterpreter;

namespace BrainfuckInterpreter.Tests
{
    [TestClass]
    public class BrainfuckInterpreterTests
    {
        private StringBuilder _consoleOutput;
        private StringWriter _stringWriter;
        private TextWriter _originalOutput;

        [TestInitialize]
        public void Setup()
        {
            _consoleOutput = new StringBuilder();
            _stringWriter = new StringWriter(_consoleOutput);
            _originalOutput = Console.Out;
            Console.SetOut(_stringWriter);
        }

        [TestCleanup]
        public void Cleanup()
        {
            Console.SetOut(_originalOutput);
            _stringWriter?.Dispose();
        }

        private Interpreter CreateInterpreter(string code)
        {
            var interpreter = new Interpreter();
            interpreter.SetContext(code);
            return interpreter;
        }

        // Вспомогательный метод для доступа к памяти интерпретатора
        private (int pointer, int[] memory) GetInterpreterState(Interpreter interpreter)
        {
            var idxField = interpreter.InterpreterMemory.GetType().GetField("_idx",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var memoField = interpreter.InterpreterMemory.GetType().GetField("_memo",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            var pointer = (int)idxField.GetValue(interpreter.InterpreterMemory);
            var memo = (char[])memoField.GetValue(interpreter.InterpreterMemory);

            // Конвертируем char в int (Brainfuck работает с байтами)
            var memory = new int[memo.Length];
            for (int i = 0; i < memo.Length; i++)
                memory[i] = (int)memo[i];

            return (pointer, memory);
        }

        [TestMethod]
        public void Test_Increment_ShouldIncreaseValue()
        {
            // Arrange
            var interpreter = CreateInterpreter("+");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(1, memory[0]);
        }

        [TestMethod]
        public void Test_Decrement_ShouldDecreaseValue()
        {
            // Arrange
            var interpreter = CreateInterpreter("++-");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(1, memory[0]); // 2 - 1 = 1
        }

        [TestMethod]
        public void Test_MoveRight_ShouldChangePointer()
        {
            // Arrange
            var interpreter = CreateInterpreter(">+");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(1, pointer); // Указатель должен быть на ячейке 1
            Assert.AreEqual(1, memory[1]); // В ячейке 1 значение 1
            Assert.AreEqual(0, memory[0]); // В ячейке 0 значение 0
        }

        [TestMethod]
        public void Test_MoveLeft_ShouldChangePointer()
        {
            // Arrange
            var interpreter = CreateInterpreter(">>+<");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(1, pointer); // Указатель на ячейке 1
            Assert.AreEqual(1, memory[2]); // Значение в ячейке 2 - 1
            Assert.AreEqual(0, memory[1]); // Ячейка 1 пуста
        }

        [TestMethod]
        public void Test_Output_ShouldPrintChar()
        {
            // Arrange
            // Устанавливаем ячейку 0 в 65 ('A')
            var interpreter = CreateInterpreter("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++.");

            // Act
            interpreter.Interpret();

            // Assert
            var res = _consoleOutput.ToString();
            Assert.AreEqual("\r\nA", res);
        }

        [TestMethod]
        public void Test_Input_ShouldReadChar()
        {
            // Arrange
            var input = new StringReader("X");
            Console.SetIn(input);
            var interpreter = CreateInterpreter(",");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(88, memory[0]); // 'X' = 88
        }

        [TestMethod]
        public void Test_Loop_ShouldExecuteWhileNonZero()
        {
            // Arrange
            // Устанавливаем ячейку 0 в 3, затем в цикле уменьшаем до 0
            var interpreter = CreateInterpreter("+++[-]");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(0, memory[0]); // Цикл должен обнулить ячейку
        }

        [TestMethod]
        public void Test_Loop_ShouldSkipWhenZero()
        {
            // Arrange
            // Ячейка 0 = 0, цикл должен пропуститься
            var interpreter = CreateInterpreter("[+]");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(0, memory[0]); // Значение не должно измениться
        }

        [TestMethod]
        public void Test_NestedLoops_ShouldWorkCorrectly()
        {
            // Arrange
            // Создаем 2x2 = 4 используя вложенные циклы
            var interpreter = CreateInterpreter("++[>++[>+<-]<-]");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            // Ожидаем: ячейка 2 = 4
            Assert.AreEqual(4, memory[2]);
        }

        [TestMethod]
        public void Test_CopyValue_ShouldDuplicateToNextCell()
        {
            // Arrange
            // Копируем значение 5 из ячейки 0 в ячейку 1
            var interpreter = CreateInterpreter("+++++[>+<-]");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(0, memory[0]); // Исходная ячейка обнулена
            Assert.AreEqual(5, memory[1]); // Значение скопировано
            Assert.AreEqual(0, pointer); // Указатель вернулся на ячейку 0
        }

        [TestMethod]
        public void Test_Addition_ShouldSumTwoNumbers()
        {
            // Arrange
            // 3 + 4 = 7
            var interpreter = CreateInterpreter("+++>++++[<+>-]");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(7, memory[0]); // Сумма в ячейке 0
            Assert.AreEqual(0, memory[1]); // Вторая ячейка обнулена
        }

        [TestMethod]
        public void Test_Multiplication_ShouldMultiplyNumbers()
        {
            // Arrange
            // 3 * 4 = 12
            var interpreter = CreateInterpreter(">+++>++++[<[>>+>+<<<-]>>>[<<<+>>>-]<<-]");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(12, memory[3]); // Произведение в ячейке 0
        }

        [TestMethod]
        public void Test_Overflow_ShouldWrapAround()
        {
            // Arrange
            // 255 + 1 = 0 (переполнение)
            var interpreter = CreateInterpreter(new string('+', 255) + "+");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(0, memory[0]); // Должно произойти переполнение
        }

        [TestMethod]
        public void Test_Underflow_ShouldWrapAround()
        {
            // Arrange
            // 0 - 1 = 255
            var interpreter = CreateInterpreter("-");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(255, memory[0]); // Должно произойти антипереполнение
        }

        [TestMethod]
        public void Test_NonCommandCharacters_ShouldBeIgnored()
        {
            // Arrange
            var interpreter = CreateInterpreter("+ + + + + // comment \n +");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(6, memory[0]); // 6 плюсов должно сработать
        }

        [TestMethod]
        public void Test_HelloWorld_ShouldOutputCorrectString()
        {
            // Arrange
            var interpreter = CreateInterpreter(">+++++++++[<++++++++>-]<.>+++++++[<++++>-]<+.+++++++..+++.>>>++++++++[<++++>-]<.>>>++++++++++[<+++++++++>-]<---.<<<<.+++.------.--------.>>+.");

            // Act
            interpreter.Interpret();

            // Assert
            // Hello World! в Brainfuck
            var res = _consoleOutput.ToString();
            Assert.AreEqual("\r\nHello World!", res);
        }

        [TestMethod]
        public void Test_ComplexLoop_ShouldTerminate()
        {
            // Arrange
            var interpreter = CreateInterpreter("+[>+<-]");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            // Программа должна завершиться, а не зависнуть
            Assert.AreEqual(0, memory[0]);
            Assert.AreEqual(1, memory[1]);
        }

        [TestMethod]
        public void Test_MultipleCells_ShouldWorkIndependently()
        {
            // Arrange
            var interpreter = CreateInterpreter("+>++>+++");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(1, memory[0]);
            Assert.AreEqual(2, memory[1]);
            Assert.AreEqual(3, memory[2]);
            Assert.AreEqual(2, pointer); // Указатель на последней ячейке
        }

        [TestMethod]
        public void Test_InputAndOutput_ShouldPreserveValue()
        {
            // Arrange
            var input = new StringReader("Z");
            
            var interpreter = CreateInterpreter(",");
            Console.SetIn(input);

            // Act
            interpreter.Interpret();
            

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(90, memory[0]); // 'Z' = 90
        }

        [TestMethod]
        public void Test_EmptyProgram_ShouldDoNothing()
        {
            // Arrange
            var interpreter = CreateInterpreter("");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(0, pointer);
            Assert.AreEqual(0, memory[0]);
        }

        [TestMethod]
        public void Test_ClearCell_UsingLoop_ShouldWork()
        {
            // Arrange
            var interpreter = CreateInterpreter("+++++[-]");

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.AreEqual(0, memory[0]);
        }

        [TestMethod]
        public void Test_ValueRange_ShouldBeByte()
        {
            // Arrange
            var interpreter = CreateInterpreter(new string('+', 300));

            // Act
            interpreter.Interpret();

            // Assert
            var (pointer, memory) = GetInterpreterState(interpreter);
            Assert.IsTrue(memory[0] >= 0 && memory[0] <= 255);
            Assert.AreEqual(300 % 256, memory[0]);
        }
    }
}