using DZ10.ZADANIE_1;
using DZ10.ZADANIE_2;
using System;
using System.IO;

namespace DZ10
{
    internal class Program
    {
        //---------------------------------------------------------------------------------------------------------------------
        //МЕТОДЫ ДЛЯ ЗАДАНИЯ 1 (ВВОД МЕРОПРИЯТИЯ И СТУДЕНТА)
        static void CreateEvent(EventManager manager)
        {
            Console.Write("Введите название мероприятия: ");
            string name = Console.ReadLine();

            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Название мероприятия не может быть пустым");
                return;
            }

            Console.Write("Введите дату (дд.мм.гггг): ");
            string dateInput = Console.ReadLine();

            if (!DateTime.TryParse(dateInput, out DateTime date))
            {
                Console.WriteLine("Неверный формат даты");
                return;
            }

            Console.Write("Введите количество участников с группы: ");
            string countInput = Console.ReadLine();

            if (!int.TryParse(countInput, out int count) || count <= 0)
            {
                Console.WriteLine("Неверное количество");
                return;
            }

            manager.CreateEvent(name, date, count);
        }
        static void ChangeStudentWillingness(EventManager manager)
        {
            Console.Write("Введите имя студента: ");
            string name = Console.ReadLine();

            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Имя студента не может быть пустым");
                return;
            }

            Console.Write("Желает участвовать? (y/n): ");
            string answer = Console.ReadLine().ToLower();

            bool wants = answer == "y" || answer == "да";
            manager.SetStudentWillingness(name, wants);
        }
        //---------------------------------------------------------------------------------------------------------------------
        //МЕТОД ДЛЯ ЗАДАНИЯ 2
        static void ProcessUserEvent(EventTracker tracker)
        {
            Console.WriteLine("\nВыберите способ ввода события:");
            Console.WriteLine("1. Выбрать из списка");
            Console.WriteLine("2. Ввести вручную");
            Console.Write("Ваш выбор: ");

            string inputChoice = Console.ReadLine();

            if (inputChoice == "1")
            {
                tracker.ShowAvailableEvents();
                Console.Write("Введите номер события: ");
                string numberInput = Console.ReadLine();

                if (int.TryParse(numberInput, out int eventNumber) && eventNumber >= 1 && eventNumber <= 7)
                {
                    string[] events = {
                    "выход нового сезона сериала Игра престолов",
                    "концерт группы Сплин в Москве",
                    "выход новой игры Cyberpunk 2077",
                    "выход новой книги Стивена Кинга",
                    "премьера фильма Мстители",
                    "фестиваль комиксов",
                    "выставка современного искусства"
                };   

                    tracker.ProcessEvent(events[eventNumber - 1]);
                }
                else
                {
                    Console.WriteLine("Неверный номер события");
                }
            }
            else if (inputChoice == "2")
            {
                Console.Write("Введите событие: ");
                string customEvent = Console.ReadLine();

                if (!string.IsNullOrEmpty(customEvent))
                {
                    tracker.ProcessEvent(customEvent);
                }
                else
                {
                    Console.WriteLine("Событие не может быть пустым");
                }
            }
            else
            {
                Console.WriteLine("Неверный выбор");
            }
        }
        //---------------------------------------------------------------------------------------------------------------------

        static void Main(string[] args)
        {
            //ZADANIE 1
            Console.WriteLine("===========================================> УПРАЖНЕНИЕ 1 <===========================================");
            Console.WriteLine("Необходимо создать программу, которая будет из текстового файла считывать всех студентов\r\nи их принадлежность к группе");

            EventManager manager = new EventManager();

            string studentsFile = "students.txt";
            string currentDirectory = Directory.GetCurrentDirectory();
            string filePath = Path.Combine(currentDirectory, studentsFile);

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл {studentsFile} не найден в папке: {currentDirectory}");
                Console.WriteLine("Создайте файл students.txt со студентами в формате:");
                Console.WriteLine("Имя Фамилия;Группа;true/false (желание участвовать)");
                Console.WriteLine("Пример содержимого файла:");
                Console.WriteLine("Иван Иванов;Группа А;true");
                Console.WriteLine("Петр Петров;Группа А;false");
                Console.WriteLine("Мария Сидорова;Группа Б;true");
                return;
            }

            Console.WriteLine("Система управления мероприятиями");
            Console.WriteLine($"Файл студентов найден: {filePath}");

            manager.LoadStudentsFromFile(studentsFile);

            bool continueProgram = true;

            while (continueProgram)
            {
                Console.WriteLine("\n=== Меню ===");
                Console.WriteLine("1. Показать студентов");
                Console.WriteLine("2. Создать мероприятие");
                Console.WriteLine("3. Изменить желание студента участвовать");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        manager.DisplayStudents();
                        break;

                    case "2":
                        CreateEvent(manager);
                        break;

                    case "3":
                        ChangeStudentWillingness(manager);
                        break;

                    case "4":
                        Console.WriteLine("Программа завершена");
                        continueProgram = false;
                        break;

                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }

            //ZADANIE 2
            Console.WriteLine("===========================================> УПРАЖНЕНИЕ 2 <===========================================");
            Console.WriteLine("Написать программу для слежения за интересующим вассобытием (выход сериала, концерт и т.д.)");

            EventTracker tracker = new EventTracker();

            Console.WriteLine("Система отслеживания событий и реакций");

            bool continueProgram2 = true;

            while (continueProgram2)
            {
                Console.WriteLine("\n=== Меню ===");
                Console.WriteLine("1. Показать всех людей");
                Console.WriteLine("2. Показать доступные события");
                Console.WriteLine("3. Ввести событие");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        tracker.ShowAllPeople();
                        break;

                    case "2":
                        tracker.ShowAvailableEvents();
                        break;

                    case "3":
                        ProcessUserEvent(tracker);
                        break;

                    case "4":
                        Console.WriteLine("Программа завершена");
                        continueProgram = false;
                        break;

                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }
    }
}