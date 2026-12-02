namespace Tumakov.Build
{
    public class Test
    {
        public static void Tests()
        {
            Console.WriteLine("Тестовый пример 1");
            Console.WriteLine("Входные данные: входные данные пусты");
            Guid idTest1 = Creator.CreateBuild();
            Console.WriteLine($"Данные в базе: {Creator.GetBuilding(idTest1)}");
            Console.WriteLine();

            Console.WriteLine("Тестовый пример 2");
            Console.WriteLine("Входные данные: (500, 10, 30, 1)");
            Guid idTest2 = Creator.CreateBuild(500, 10, 30, 1);
            Console.WriteLine($"Данные в базе: {Creator.GetBuilding(idTest2)}");
            Console.WriteLine();

            Console.WriteLine("Тестовый пример 3");
            Console.WriteLine("Входные данные: ((float)500, (byte)10, 30)");
            Guid idTest3 = Creator.CreateBuild((float)500, (byte)10, 30);
            Console.WriteLine($"Данные в базе: {Creator.GetBuilding(idTest3)}");
            Console.WriteLine();

            Console.WriteLine("Чтение данных хэш-таблицы");
            Creator.ReadHashtable();
            Console.WriteLine();

            Console.WriteLine($"Удаление тестового примера 2, id {idTest2}");
            Creator.CloseAccount(idTest2);
            Console.WriteLine();

            Console.WriteLine("Чтение данных хэш-таблицы");
            Creator.ReadHashtable();
            Console.WriteLine();

        }
    }
}
