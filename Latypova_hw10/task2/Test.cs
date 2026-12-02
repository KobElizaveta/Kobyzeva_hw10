namespace Latypova_hw10.task2
{
    internal class Test
    {
        public static void Tests()
        {
            Main main = new Main();
            main.PrintPeoples();
            Console.WriteLine();
            main.PrintEvents();
            Console.WriteLine();

            string testActivity1 = "Выход сериала";
            Console.WriteLine($"Произойдет событие: {testActivity1}");
            main.NewActivity(testActivity1);
            Console.WriteLine();

            string testActivity2 = "Мастер-класс по рисованию";
            Console.WriteLine($"Произойдет событие: {testActivity2}");
            main.NewActivity(testActivity2);
            Console.WriteLine();

            string testActivity3 = "Птички пропоют";
            Console.WriteLine($"Произойдет событие: {testActivity3}");
            main.NewActivity(testActivity3);
            Console.WriteLine();
        }
    }
}
