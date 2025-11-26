using System;
using Tymakov11_DZ10.DOMZADANIE_11._1;
using Tymakov11_DZ10.ZADANIE_11._1;
using ZADANIE_11._2;
using DOMZADANIE_11._2;

namespace Tymakov11_DZ10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ZADANIE 11.1
            Console.WriteLine("===========================================> УПРАЖНЕНИЕ 11.1 <===========================================");
            Console.WriteLine("Банковский счёт, только с фабричным классами, новыми модификаторами у констукторов и перегруженные методы");

            // Создание счетов через фабрику
            string account1 = FactoryBankAccount.CreateAccount("Кустов Иван");
            string account2 = FactoryBankAccount.CreateAccount("Дина Сергеевна", 1000m);

            // Получение счетов и операции с ними
            BankAccount acc1 = FactoryBankAccount.GetAccount(account1);
            BankAccount acc2 = FactoryBankAccount.GetAccount(account2);

            if (acc1 != null)
            {
                acc1.Deposit(315);
                Console.WriteLine($"Счет {acc1.AccountNumber}: Обладатель -> {acc1.OwnerName}, Баланс -> {acc1.Balance}");
            }

            if (acc2 != null)
            {
                acc2.Withdraw(101);
                Console.WriteLine($"Счет {acc2.AccountNumber}: Обладатель -> {acc2.OwnerName}, Баланс -> {acc2.Balance}");
            }

            // Закрытие счета
            bool closed = FactoryBankAccount.CloseAccount(account1);
            Console.WriteLine($"Счет {account1} закрыт: {closed}");

            // Проверка закрытого счета
            BankAccount closedAcc = FactoryBankAccount.GetAccount(account1);
            Console.WriteLine($"Закрытый счет доступен: {closedAcc != null}");


            //ZADANIE 11.2
            Console.WriteLine("===========================================> УПРАЖНЕНИЕ 11.2 <===========================================");
            Console.WriteLine("Банковский счёт, только с фабричным классами, новыми модификаторами у констукторов и перегруженные методы");

            // Создание счетов через фабрику
            string account3 = BankAccountFactory.CreateAccount("Кустов Иван");
            string account4 = BankAccountFactory.CreateAccount("Дина Сергеевна", 1000m);

            // Получение счетов и операции с ними
            AccountBank acc3 = BankAccountFactory.GetAccount(account3);
            AccountBank acc4 = BankAccountFactory.GetAccount(account4);

            if (acc3 != null)
            {
                acc3.Deposit(200);
                Console.WriteLine($"Счет {acc3.AccountNumber}: Обладатель -> {acc3.OwnerName}, Баланс -> {acc3.Balance}");
            }

            if (acc4 != null)
            {
                acc4.Withdraw(10);
                Console.WriteLine($"Счет {acc4.AccountNumber}: Обладатель -> {acc4.OwnerName}, Баланс -> {acc4.Balance}");
            }

            // Закрытие счета
            bool close = BankAccountFactory.CloseAccount(account3);
            Console.WriteLine($"Счет {account3} закрыт: {close}");

            // Проверка закрытого счета
            AccountBank closeAcc = BankAccountFactory.GetAccount(account3);
            Console.WriteLine($"Закрытый счет доступен: {closeAcc != null}");


            //DOMZADANIE 11.1
            Console.WriteLine("===========================================> ДОМАШНЕЕ ЗАДАНИЕ 11.1 <===========================================");
            Console.WriteLine("Тестовый пример работы классов для задания со зданиями (модификационный от домашнего задания 7.1)");

            // Создание зданий через фабрику
            int building1 = Creator.CreateBuild(30.5, 10, 100, 4);
            int building2 = Creator.CreateBuild(45.2, 15, 150, 5);
            int building3 = Creator.CreateBuild(999, 25.0, 8, 64, 2);

            // Получение зданий
            Building b1 = Creator.GetBuilding(building1);
            Building b2 = Creator.GetBuilding(building2);
            Building b3 = Creator.GetBuilding(999);

            Console.WriteLine("\nИнформация о созданных зданиях:");
            b1.PrintInfo();
            Console.WriteLine();
            b2.PrintInfo();
            Console.WriteLine();
            b3.PrintInfo();

            // Тестирование удаления
            Console.WriteLine($"\nУдаление здания {building2}: {Creator.RemoveBuilding(building2)}");

            // Проверка удаления
            Building deletedBuilding = Creator.GetBuilding(building2);
            Console.WriteLine($"Проверка удаленного здания: {deletedBuilding == null}");


            //DOMZADANIE 11.2
            Console.WriteLine("===========================================> ДОМАШНЕЕ ЗАДАНИЕ 11.2 <===========================================");
            Console.WriteLine("Тестовый пример работы классов для задания со зданиями (модификационный от домашнего задания 7.1)");

            // Создание зданий через фабрику
            int building4 = CreatorTwo.CreateBuild(35.0, 12, 120, 4);
            int building5 = CreatorTwo.CreateBuild(50.5, 18, 180, 6);
            int building6 = CreatorTwo.CreateBuild(888,2.0, 12, 96, 3);

            // Получение зданий
            BuildingTwo b4 = CreatorTwo.GetBuilding(building4);
            BuildingTwo b5 = CreatorTwo.GetBuilding(building5);
            BuildingTwo b6 = CreatorTwo.GetBuilding(888);

            Console.WriteLine("\nИнформация о созданных зданиях:");
            b4.PrintInfo();
            Console.WriteLine();
            b5.PrintInfo();
            Console.WriteLine();
            b6.PrintInfo();

            // Тестирование удаления
            Console.WriteLine($"\nУдаление здания {building5}: {CreatorTwo.RemoveBuilding(building5)}");

            // Проверка удаления
            BuildingTwo deleteBuilding = CreatorTwo.GetBuilding(building5);
            Console.WriteLine($"Проверка удаленного здания: {deleteBuilding == null}");
        }
    }
}