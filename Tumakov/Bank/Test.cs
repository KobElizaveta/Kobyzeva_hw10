using Tumakov.Bank.Enum;

namespace Tumakov.Bank
{
    public class Test
    {
        public static void Tests()
        { 
            Console.WriteLine("Тестовый пример 1");
            Console.WriteLine("Входные параметры: входные параметры пусты ");
            string numberTest1 = AddAccount.CreateAccount();
            BankAccount test1 = AddAccount.GetAccount(numberTest1);
            Console.WriteLine();

            Console.WriteLine("Тестовый пример 2");
            TypeAccount typeTest2 = TypeAccount.CreditAccount;
            Console.WriteLine($"Входные параметры: {typeTest2.ToString()}");
            string numberTest2 = AddAccount.CreateAccount(typeTest2);
            BankAccount test2 = AddAccount.GetAccount(numberTest2);
            Console.WriteLine();

            Console.WriteLine("Тестовый пример 3");
            TypeAccount typeTest3 = TypeAccount.CreditAccount;
            decimal balanceTest3 = 10000;
            Console.WriteLine($"Входные параметры: {typeTest3.ToString()}, {balanceTest3}");
            string numberTest3 = AddAccount.CreateAccount(typeTest3, balanceTest3);
            BankAccount test3 = AddAccount.GetAccount(numberTest3);
            Console.WriteLine();

            Console.WriteLine("Чтение хэш-таблицы");
            AddAccount.ReadHashtable();
            Console.WriteLine();

            Console.WriteLine("Удаление теста 2");
            AddAccount.CloseAccount(numberTest2);
            Console.WriteLine();

            Console.WriteLine("Чтение хэш-таблицы");
            AddAccount.ReadHashtable();
            Console.WriteLine();

            Console.WriteLine("ЗАДАНИЕ ДЛЯ УПРАЖНЕНИЯ 12.1");
            Console.WriteLine();
            Console.WriteLine("Создан Тестовый пример 4");
            decimal balancetest4 = (decimal)0;
            TypeAccount typeTest4 = TypeAccount.DepositeAccount;
            string numberTest4 = AddAccount.CreateAccount(typeTest4, balancetest4);
            BankAccount test4 = AddAccount.GetAccount(numberTest4);
            Console.WriteLine("Чтение хэш-таблицы");
            AddAccount.ReadHashtable();

            Console.WriteLine();
            Console.WriteLine($" Тест 1 равен Тесту 2? {test1 == test4}");
            Console.WriteLine($"Тест 1 не равне Тесту 3? {test1 != test3}");
            Console.WriteLine($"Тест1.Equals(Тест4) {test1.Equals(test4)}");
            Console.WriteLine($"Тест1.GetHashCode() {test1.GetHashCode()}");
            Console.WriteLine();
        }
    }
}
