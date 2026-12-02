
namespace TumakovConsole
{
    internal class Program
    {
        static void Task11_1()
        {
            Console.WriteLine("Упражнение 11.1-11.2");
            Tumakov.Bank.Test.Tests();
        }

        static void TaskHW11_1()
        {
            Console.WriteLine("Домашнее задание 11.1-11.2");
            Tumakov.Build.Test.Tests();
        }

        static void Task12_1()
        {
            Console.WriteLine("Упражнение 12.1");
            Tumakov.Bank.Test.Tests();
        }

        static void Task12_2()
        {
            Console.WriteLine("Упражнение 12.2");
            Tumakov.RationalNumber.Test.Tests();
        }

        static void TaskHW12_1()
        {
            Console.WriteLine("Домашнее задание 12.1");
            Tumakov.ComplexNumber.Test.Tests();
        }

        static void TaskHW12_2()
        {
            Console.WriteLine("Домашнее задание 12.2");
            Tumakov.Books.Test.Tests();
        }

        static void Main(string[] args)
        {
            /*Task11_1();
            TaskHW11_1();

            Task12_1();*/
            Task12_2();

            /*TaskHW12_1();
            TaskHW12_2();*/
        }
    }
}
