using System;
using System.Collections.Generic;
using System.Text;

namespace Tumakov.ComplexNumber
{
    public class Test
    {
        public static void Tests()
        {
            Number num1 = new Number("10 + 5i");
            Number num2 = new Number("-2 - 7i");
            Number num3 = new Number("10 + 5i");
            Console.WriteLine($"Первое число: {num1.ToString()}");
            Console.WriteLine($"Второе число: {num2.ToString()}");

            Console.WriteLine($"Сумма: {num1 + num2}");
            Console.WriteLine($"Разность: {num1 - num2}");
            Console.WriteLine($"Умножение: {num1 * num2}");

            Console.WriteLine($"Третье число: {num3.ToString()}");
            Console.WriteLine($"Равенство первого и третьего: {num1 == num3}");
            Console.WriteLine($"Равенство первого и второго: {num1 == num2}");
            Console.WriteLine();
        }
    }
}
