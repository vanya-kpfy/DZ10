using System;
using System.Collections;
using System.Linq;

namespace Tymakov11_DZ10.ZADANIE_11._1
{
    // Фабричный класс для создания банковских счетов
    public static class FactoryBankAccount
    {
        private static Hashtable accounts = new Hashtable();

        // Перегруженные методы создания счета
        public static string CreateAccount(string ownerName)
        {
            string accountNumber = GenerateAccountNumber();
            BankAccount account = new BankAccount(accountNumber, ownerName);
            accounts[accountNumber] = account;
            return accountNumber;
        }
        public static string CreateAccount(string ownerName, decimal initialBalance)
        {
            string accountNumber = GenerateAccountNumber();
            BankAccount account = new BankAccount(accountNumber, ownerName, initialBalance);
            accounts[accountNumber] = account;
            return accountNumber;
        }

        // Метод для получения счета по номеру
        public static BankAccount GetAccount(string accountNumber)
        {
            return accounts[accountNumber] as BankAccount;
        }

        // Метод закрытия счета
        public static bool CloseAccount(string accountNumber)
        {
            if (accounts.ContainsKey(accountNumber))
            {
                accounts.Remove(accountNumber);
                return true;
            }
            return false;
        }

        // Генератор номера счета
        private static string GenerateAccountNumber()
        {
            string guid = Guid.NewGuid().ToString("N");
            string numbersOnly = new string(guid.Where(char.IsDigit).ToArray());

            // Если цифр меньше 10, дополняем нулями
            if (numbersOnly.Length < 20)
            {
                numbersOnly = numbersOnly.PadRight(20, '0');
            }

            return numbersOnly.Substring(0, 20);
        }
    }
}