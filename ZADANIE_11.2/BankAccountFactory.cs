using System;
using System.Collections;
using System.Linq;

namespace ZADANIE_11._2
{
    public static class BankAccountFactory
    {
        private static Hashtable accounts = new Hashtable();

        public static string CreateAccount(string ownerName)
        {
            string accountNumber = GenerateAccountNumber();
            AccountBank account = new AccountBank(accountNumber, ownerName);
            accounts[accountNumber] = account;
            return accountNumber;
        }

        public static string CreateAccount(string ownerName, decimal initialBalance)
        {
            string accountNumber = GenerateAccountNumber();
            AccountBank account = new AccountBank(accountNumber, ownerName, initialBalance);
            accounts[accountNumber] = account;
            return accountNumber;
        }

        public static AccountBank GetAccount(string accountNumber)
        {
            return accounts[accountNumber] as AccountBank;
        }

        public static bool CloseAccount(string accountNumber)
        {
            if (accounts.ContainsKey(accountNumber))
            {
                accounts.Remove(accountNumber);
                return true;
            }
            return false;
        }

        private static string GenerateAccountNumber()
        {
            string guid = Guid.NewGuid().ToString("N");
            string numbersOnly = new string(guid.Where(char.IsDigit).ToArray());

            if (numbersOnly.Length < 20)
                numbersOnly = numbersOnly.PadRight(20, '0');

            return numbersOnly.Substring(0, 20);
        }
    }
}