using System;
using Tymakov12_DZ10.DOMZADANIE_12._1;
using Tymakov12_DZ10.DOMZADANIE_12._2;
using Tymakov12_DZ10.ZADANIE_12._1;
using Tymakov12_DZ10.ZADANIE_12._2;

namespace Tymakov12_DZ10
{
    internal class Program
    {
        //МЕТОДЫ ДЛЯ ЗАДАНИЯ 12.1 (СОЗДАНЫ ДЛЯ ОПТИМИЗАЦИИ КОДА)----------------------------------------------------------------
        static int InputNumber(string prompt)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                Console.Write(prompt + ": ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int number))
                {
                    return number;
                }
                Console.WriteLine("Ошибка: введите целое число");
                Console.WriteLine($"Осталось попыток: {2 - attempt}");
            }
            Console.WriteLine("Превышено количество попыток. Используется значение по умолчанию 1");
            return 1;
        }

        static void TestException1()
        {
            try
            {
                new RationalNumber(1, 0);
                Console.WriteLine("Создание дроби 1/0 - Ошибка: исключение не было вызвано");
            }
            catch (Exception e)
            {
                Console.WriteLine("Создание дроби 1/0 - Ошибка: " + e.Message);
            }
        }

        static void TestException2()
        {
            try
            {
                RationalNumber zero = new RationalNumber(0, 1);
                RationalNumber r1 = new RationalNumber(1, 2);
                RationalNumber result = r1 / zero;
                Console.WriteLine("Деление на ноль - Ошибка: исключение не было вызвано");
            }
            catch (Exception e)
            {
                Console.WriteLine("Деление на ноль - Ошибка: " + e.Message);
            }
        }

        static void TestException3()
        {
            try
            {
                RationalNumber zero = new RationalNumber(0, 1);
                RationalNumber r1 = new RationalNumber(1, 2);
                RationalNumber result = r1 % zero;
                Console.WriteLine("Остаток от деления на ноль - Ошибка: исключение не было вызвано");
            }
            catch (Exception e)
            {
                Console.WriteLine("Остаток от деления на ноль - Ошибка: " + e.Message);
            }
        }

        static void TestException4()
        {
            try
            {
                new RationalNumber(0, 0);
                Console.WriteLine("Создание дроби 0/0 - Ошибка: исключение не было вызвано");
            }
            catch (Exception e)
            {
                Console.WriteLine("Создание дроби 0/0 - Ошибка: " + e.Message);
            }
        }
        //---------------------------------------------------------------------------------------------------------------------

        //МЕТОД ДЛЯ ДОМАШНЕГО ЗАДАНИЯ 12.1 (СОЗДАНЫ ДЛЯ ОПТИМИЗАЦИИ КОДА, ЧТОБЫ МОЖНО БЫЛО РАБОТАТЬ С ЛЮБЫМИ КОМПЛЕКСНЫМИ ЧИСЛАМИ НЕ МЕНЯЯ ИХ, А ВВЕДЯ В КОНСОЛЬ)
        static double InputDouble(string prompt)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                Console.Write(prompt + ": ");
                string input = Console.ReadLine();
                if (double.TryParse(input, out double number))
                {
                    return number;
                }
                Console.WriteLine("Ошибка: введите число");
                Console.WriteLine($"Осталось попыток: {2 - attempt}");
            }

            Console.WriteLine("Превышено количество попыток. Используется значение по умолчанию 0");
            return 0;
        }
        //---------------------------------------------------------------------------------------------------------------------

        // МЕТОДЫ ДЛЯ ДОМАШНЕГО ЗАДАНИЯ 12.2 (МЕТОДЫ СРАВНЕНИЯ ДЛЯ ДЕЛЕГАТА)
        static int CompareByTitle(Book book1, Book book2)
        {
            return string.Compare(book1.Title, book2.Title);
        }

        static int CompareByAuthor(Book book1, Book book2)
        {
            return string.Compare(book1.Author, book2.Author);
        }

        static int CompareByPublisher(Book book1, Book book2)
        {
            return string.Compare(book1.Publisher, book2.Publisher);
        }
        //---------------------------------------------------------------------------------------------------------------------

        static void Main(string[] args)
        {
            //ZADANIE 12.1
            Console.WriteLine("===========================================> УПРАЖНЕНИЕ 12.1 <===========================================");
            Console.WriteLine("Тестирование переопределенных методов в AccountBankModified");

            // Создание счетов
            BankAccountModified account1 = new BankAccountModified("123", "Кустов Иван", 1000m);
            BankAccountModified account2 = new BankAccountModified("123", "Дина Сергеевна", 10000m);
            BankAccountModified account3 = new BankAccountModified("456", "Сергей Жуков", 5000m);
            BankAccountModified account4 = account1;

            // Тестирование оператора ==
            Console.WriteLine($"account1 == account2: {account1 == account2}");
            Console.WriteLine($"account1 == account3: {account1 == account3}");
            Console.WriteLine($"account1 == account4: {account1 == account4}");

            // Тестирование оператора !=
            Console.WriteLine($"account1 != account2: {account1 != account2}");
            Console.WriteLine($"account1 != account3: {account1 != account3}");

            // Тестирование метода Equals
            Console.WriteLine($"Equals(account2): {account1.Equals(account2)}");
            Console.WriteLine($"Equals(account3): {account1.Equals(account3)}");
            Console.WriteLine($"Equals(null): {account1.Equals(null)}");

            // Тестирование метода GetHashCode
            Console.WriteLine($"HashCode1 {account1.GetHashCode()}");
            Console.WriteLine($"HashCode2 {account2.GetHashCode()}");
            Console.WriteLine($"HashCode3 {account3.GetHashCode()}");

            // Тестирование метода ToString
            Console.WriteLine("\nToStringTest");
            Console.WriteLine(account1.ToString());
            Console.WriteLine(account2);
            Console.WriteLine(account3);


            //ZADANIE 12.2
            Console.WriteLine("===========================================> УПРАЖНЕНИЕ 12.2 <===========================================");
            Console.WriteLine("Тестирование переопределенных методов для опреций над рациональными числами");

            try
            {
                // Ввод первой дроби
                Console.WriteLine("Введите первую дробь:");
                int num1 = InputNumber("Числитель");
                int den1 = InputNumber("Знаменатель");
                RationalNumber r1 = new RationalNumber(num1, den1);

                // Ввод второй дроби
                Console.WriteLine("\nВведите вторую дробь:");
                int num2 = InputNumber("Числитель");
                int den2 = InputNumber("Знаменатель");
                RationalNumber r2 = new RationalNumber(num2, den2);

                // Ввод операции
                Console.Write("\nВведите операцию (+, -, *, /, %): ");
                string operation = Console.ReadLine();

                // Выполнение операции
                Console.WriteLine($"\nВычисление: {r1} {operation} {r2}");
                switch (operation)
                {
                    case "+":
                        Console.WriteLine("Результат: " + (r1 + r2));
                        break;
                    case "-":
                        Console.WriteLine("Результат: " + (r1 - r2));
                        break;
                    case "*":
                        Console.WriteLine("Результат: " + (r1 * r2));
                        break;
                    case "/":
                        Console.WriteLine("Результат: " + (r1 / r2));
                        break;
                    case "%":
                        Console.WriteLine("Результат: " + (r1 % r2));
                        break;
                    default:
                        Console.WriteLine("Неизвестная операция");
                        break;
                }
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Ошибка создания дроби: " + e.Message);
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine("Ошибка деления: " + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Неожиданная ошибка: " + e.Message);
            }

            // Тестирование исключений
            Console.WriteLine("\nТЕСТИРОВАНИЕ ИСКЛЮЧЕНИЙ ДЛЯ ПРОВЕРКИ КОДА НА ОПТИМИЗАЦИЮ ВСЕХ ОШИБОК -->");
            TestException1();
            TestException2();
            TestException3();
            TestException4();


            //DOMZADANIE 12.1
            Console.WriteLine("===========================================> ДОМАШНЕЕ ЗАДАНИЕ 12.1 <===========================================");
            Console.WriteLine("Тестирование переопределенных методов для операций над комплексными числами");

            try
            {
                // Ввод первого комплексного числа
                Console.WriteLine("\nВведите первое комплексное число:");
                double real1 = InputDouble("Действительная часть");
                double imag1 = InputDouble("Мнимая часть");
                ComplexNumber c1 = new ComplexNumber(real1, imag1);

                // Ввод второго комплексного числа
                Console.WriteLine("\nВведите второе комплексное число:");
                double real2 = InputDouble("Действительная часть");
                double imag2 = InputDouble("Мнимая часть");
                ComplexNumber c2 = new ComplexNumber(real2, imag2);

                // Ввод операции
                Console.Write("\nВведите операцию (+, -, *, ==): ");
                string operation = Console.ReadLine();

                // Выполнение операции
                Console.WriteLine($"\nВычисление: ({c1}) {operation} ({c2})");

                switch (operation)
                {
                    case "+":
                        ComplexNumber sum = c1 + c2;
                        Console.WriteLine("Результат сложения: " + sum);
                        break;

                    case "-":
                        ComplexNumber diff = c1 - c2;
                        Console.WriteLine("Результат вычитания: " + diff);
                        break;

                    case "*":
                        ComplexNumber product = c1 * c2;
                        Console.WriteLine("Результат умножения: " + product);
                        break;

                    case "==":
                        bool areEqual = c1 == c2;
                        Console.WriteLine("Результат сравнения: " + areEqual);
                        break;

                    default:
                        Console.WriteLine("Неизвестная операция");
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Ошибка: " + e.Message);
            }


            //DOMZADANIE 12.2
            Console.WriteLine("===========================================> ДОМАШНЕЕ ЗАДАНИЕ 12.2 <===========================================");
            Console.WriteLine("Написать делегат, с помощью которого реализуется сортировка книг");

            // Создание массива книг (современные книги)
            Book[] bookArray = new Book[]
            {
            new Book("Гарри Поттер и философский камень", "Джоан Роулинг", "Росмэн"),
            new Book("Властелин колец", "Джон Толкин", "АСТ"),
            new Book("Игра престолов", "Джордж Мартин", "Эксмо"),
            new Book("Шерлок Холмс", "Артур Конан Дойл", "Азбука"),
            new Book("451 градус по Фаренгейту", "Рэй Брэдбери", "Просвещение"),
            new Book("1984", "Джордж Оруэлл", "Амфора"),
            new Book("Маленький принц", "Антуан де Сент-Экзюпери", "Детская литература"),
            new Book("Алиса в стране чудес", "Льюис Кэрролл", "Рипол Классик")
            };

            BookContainer container = new BookContainer(bookArray);

            Console.WriteLine("\nИсходный список книг:");
            container.PrintBooks();

            // Сортировка по названию
            Console.WriteLine("\nСортировка по названию:");
            container.SortBooks(CompareByTitle);
            container.PrintBooks();

            // Сортировка по автору
            Console.WriteLine("\nСортировка по автору:");
            BookContainer.BookComparison authorComparison = new BookContainer.BookComparison(CompareByAuthor);
            container.SortBooks(authorComparison);
            container.PrintBooks();

            // Сортировка по издательству
            Console.WriteLine("\nСортировка по издательству:");
            container.SortBooks(CompareByPublisher);
            container.PrintBooks();

            // Тестирование разных критериев сортировки
            Console.WriteLine("\nДОПОЛНИТЕЛЬНЫЕ ТЕСТЫ ДЛЯ РАЗНЫХ КРИТЕРИЕВ СОРТИРОВКИ");

            Book[] testBooks = new Book[]
            {
            new Book("Код да Винчи", "Дэн Браун", "АСТ"),
            new Book("Ангелы и демоны", "Дэн Браун", "Эксмо"),
            new Book("Унесенные ветром", "Маргарет Митчелл", "Азбука"),
            new Book("Дюна", "Фрэнк Герберт", "Просвещение"),
            new Book("Сто лет одиночества", "Габриэль Гарсиа Маркес", "Амфора")
            };

            BookContainer testContainer = new BookContainer(testBooks);

            Console.WriteLine("Исходный список:");
            testContainer.PrintBooks();

            Console.WriteLine("По названию:");
            testContainer.SortBooks(CompareByTitle);
            testContainer.PrintBooks();

            Console.WriteLine("По автору:");
            testContainer.SortBooks(CompareByAuthor);
            testContainer.PrintBooks();

            Console.WriteLine("По издательству:");
            testContainer.SortBooks(CompareByPublisher);
            testContainer.PrintBooks();
        }
    }
}