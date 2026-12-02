using Latypova_hw10.task1;

namespace Latypova_hw10
{
    internal class Program
    {
        static void Task1()
        {
            Console.WriteLine("Задача 1");
            var organizator = new Organisation();
            var event1 = AddEvent.CreateEvent("Мероприятие первое", new DateOnly(2026, 12, 7), 5, 3);
            var event2 = AddEvent.CreateEvent("Мероприятие второе", new DateOnly(2026, 12, 8), 5, 0);
            organizator.ChoiceParticipants();
            Console.WriteLine("Программа выполнилась");
        }

        static void Task2()
        {
            Console.WriteLine("Задача 2");
            Latypova_hw10.task2.Test.Tests();
        }

        static void Main(string[] args)
        {
            Task1();
            Task2();
        }
    }
}
