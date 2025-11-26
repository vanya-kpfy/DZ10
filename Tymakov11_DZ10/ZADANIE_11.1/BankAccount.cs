using System;
using System.Collections;

namespace Tymakov11_DZ10.ZADANIE_11._1
{
    // Класс банковского счета
    public class BankAccount
    {
        public string AccountNumber { get; }
        public decimal Balance { get; private set; }
        public string OwnerName { get; }

        // Конструкторы с internal модификатором доступа
        internal BankAccount(string accountNumber, string ownerName)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            Balance = 0;
        }
        internal BankAccount(string accountNumber, string ownerName, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            Balance = initialBalance;
        }
        public void Deposit(decimal amount)
        {
            if (amount > 0)
                Balance += amount;
        }
        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && Balance >= amount)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
    }
}