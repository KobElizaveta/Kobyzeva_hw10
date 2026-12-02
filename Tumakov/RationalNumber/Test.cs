using System.Security.Cryptography;

namespace Tumakov.RationalNumber
{
    public class Test
    {
        public static void Tests()
        {

            var number1 = AddNumber.NewNumber((float)1.2, (float)5.9);
            var number2 = AddNumber.NewNumber((float)1.2);
            var number3 = AddNumber.NewNumber("2/9");
            var number4 = AddNumber.NewNumber((int)-1, (int)9);
            Console.WriteLine($"Первое число: {number1.ToString()}");
            Console.WriteLine($"Второе число: {number2.ToString()}");
            Console.WriteLine($"Третье число: {number3.ToString()}");
            Console.WriteLine($"Четвертое число: {number4.ToString()}");
            Console.WriteLine();

            Console.WriteLine($"Число 1 равно числу 2? {number1 == number2}");
            Console.WriteLine($"Число 3 больше числа 2? {number3 > number2}");
            Console.WriteLine($"Число 3 больше или равно числу 4? {number3 >= number4}");
            Console.WriteLine($"Число ++1 {(++number1).ToString()}");
            Console.WriteLine($"Число 3 + число 2 = {(number3 + number2).ToString()}");
            Console.WriteLine($"Число 3 / число 2 = {(number3 / number2).ToString()}");
            Console.WriteLine($"Число 1 % число 2 = {(number1 % number2).ToString()}");
        }
    }
}
