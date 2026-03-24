using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace pr14_1
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("n = ");
                int n = int.Parse(Console.ReadLine());
                while (n <= 0)
                {
                    Console.WriteLine("Ошибка, n не может быть меньше или больше 0, попробуйте ещё раз...");
                    Console.Write("n = ");
                    n = int.Parse(Console.ReadLine());
                }

                Stack stack = new Stack();
                for (int i = 1; i <= n; i++)
                {
                    stack.Push(i);
                }

                Console.WriteLine($"Размерность стека = {stack.Count}");
                Console.WriteLine($"Верхний элемент стека = {stack.Peek()}");

                Console.Write("Содержимое стека = ");
                int[] numbers = new int[stack.Count];
                for (int i = 0; i < numbers.Length; i++)
                {
                    numbers[i] = (int)stack.Pop();
                }
                for (int i = 0; i < numbers.Length; i++)
                {
                    Console.Write($"{numbers[i]} ");
                }

                Console.WriteLine($"\nНовая размерность стека = {stack.Count}");
                Console.ReadKey();
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка, неверный формат данных");
                Console.ReadLine();
                return;
            }
        }
    }
}
