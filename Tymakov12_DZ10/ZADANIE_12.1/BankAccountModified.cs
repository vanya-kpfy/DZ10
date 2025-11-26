using System;

namespace Tymakov12_DZ10.ZADANIE_12._1
{
    public class BankAccountModified
    {
        public string AccountNumber { get; }
        public decimal Balance { get; private set; }
        public string OwnerName { get; }

        public BankAccountModified(string accountNumber, string ownerName)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            Balance = 0;
        }

        public BankAccountModified(string accountNumber, string ownerName, decimal initialBalance)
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

        // Переопределение оператора ==
        public static bool operator ==(BankAccountModified account1, BankAccountModified account2)
        {
            if (ReferenceEquals(account1, account2))
                return true;

            if (account1 is null || account2 is null)
                return false;

            return account1.AccountNumber == account2.AccountNumber && account1.OwnerName == account2.OwnerName && account1.Balance == account2.Balance;
        }

        // Переопределение оператора !=
        public static bool operator !=(BankAccountModified account1, BankAccountModified account2)
        {
            return !(account1 == account2);
        }

        // Переопределение метода Equals
        public override bool Equals(object obj)
        {
            if (obj is BankAccountModified otherAccount)
            {
                return this == otherAccount;
            }
            return false;
        }

        // Простой GetHashCode
        public override int GetHashCode()
        {
            return (AccountNumber + OwnerName + Balance).GetHashCode();
        }

        // Переопределение метода ToString
        public override string ToString()
        {
            return $"Счет: {AccountNumber}, Владелец: {OwnerName}, Баланс: {Balance}";
        }
    }
}