using System.Collections;
using Tumakov.Bank.Enum;

namespace Tumakov.Bank
{
    public class AddAccount
    {
        private static Hashtable _accounts = new Hashtable();

        public static string CreateAccount()
        {
            TypeAccount type = TypeAccount.DepositeAccount;
            var account = new BankAccount(type);
            _accounts.Add(account.Number, account);
            return account.Number;
        }
        public static string CreateAccount(TypeAccount type)
        {
            var account = new BankAccount(type);
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public static string CreateAccount(TypeAccount type, decimal balance)
        {
            var account = new BankAccount(type, balance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public static BankAccount GetAccount(string number)
        {
            if (_accounts.ContainsKey(number))
            {
                return (BankAccount)_accounts[number];
            }
            else
            {
                return null;
            }
        }

        public static void ReadHashtable()
        {
            if (_accounts.Count == 0)
            {
                Console.WriteLine();
                return;
            }

            foreach (DictionaryEntry bank in _accounts)
            {
                BankAccount bankAccount = (BankAccount)bank.Value;
                Console.WriteLine($"{bankAccount.ToString()}");
            }
        }

        public static bool CloseAccount(string number)
        {
            if (_accounts.ContainsKey(number))
            {
                _accounts.Remove(number);
                Console.WriteLine($"Счет {number} закрыт");
                return true;
            }
            else
            {
                Console.WriteLine($"Счет {number} не найден. Выполнить операцию не удалось");
                return false;
            }
        }
    }
}
