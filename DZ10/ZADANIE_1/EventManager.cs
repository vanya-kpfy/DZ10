using System;
using System.Collections.Generic;
using System.IO;

namespace DZ10.ZADANIE_1
{
    public class EventManager
    {
        private List<Student> students;
        private List<Event> events;

        public EventManager()
        {
            students = new List<Student>();
            events = new List<Event>();
        }

        public void LoadStudentsFromFile(string filename)
        {
            try
            {
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), filename);

                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Файл {filename} не найден по пути: {filePath}");
                    return;
                }

                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] parts = line.Split(';');
                    if (parts.Length >= 2)
                    {
                        string name = parts[0].Trim();
                        string group = parts[1].Trim();

                        if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(group))
                        {
                            Student student = new Student(name, group);
                            if (parts.Length >= 3)
                            {
                                if (bool.TryParse(parts[2].Trim(), out bool wantsToParticipate))
                                {
                                    student.WantsToParticipate = wantsToParticipate;
                                }
                            }
                            students.Add(student);
                        }
                    }
                }
                Console.WriteLine($"Загружено {students.Count} студентов");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке файла: {ex.Message}");
            }
        }

        public void CreateEvent(string eventName, DateTime date, int studentsPerGroup)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Нет загруженных студентов");
                return;
            }

            Event newEvent = new Event(eventName, date, studentsPerGroup);

            // Получаем список групп без LINQ
            List<string> groups = new List<string>();
            foreach (Student student in students)
            {
                if (!groups.Contains(student.Group))
                {
                    groups.Add(student.Group);
                }
            }

            if (groups.Count < 2)
            {
                Console.WriteLine("Ошибка: для розыгрыша нужно как минимум 2 группы");
                return;
            }

            Console.WriteLine($"\nСоздание мероприятия: {eventName}");
            Console.WriteLine($"Дата: {date:dd.MM.yyyy}, по {studentsPerGroup} человека с группы");
            Console.WriteLine($"Всего групп: {groups.Count}");

            AddWillingParticipants(newEvent, groups, studentsPerGroup);
            AddRandomParticipants(newEvent, groups, studentsPerGroup);

            events.Add(newEvent);
            SaveEventToFile(newEvent);
            Console.WriteLine($"Мероприятие создано! Участников: {newEvent.Participants.Count}");
        }

        private void AddWillingParticipants(Event newEvent, List<string> groups, int studentsPerGroup)
        {
            // Получаем желающих студентов
            List<Student> willingStudents = new List<Student>();
            foreach (Student student in students)
            {
                if (student.WantsToParticipate)
                {
                    willingStudents.Add(student);
                }
            }

            foreach (string group in groups)
            {
                // Получаем желающих из текущей группы
                List<Student> groupWilling = new List<Student>();
                foreach (Student student in willingStudents)
                {
                    if (student.Group == group)
                    {
                        groupWilling.Add(student);
                    }
                }

                int toAdd = Math.Min(studentsPerGroup, groupWilling.Count);

                for (int i = 0; i < toAdd; i++)
                {
                    if (i < groupWilling.Count)
                    {
                        Student student = groupWilling[i];
                        newEvent.Participants.Add(student);
                        student.EventsParticipated++;
                        Console.WriteLine($"Добавлен желающий: {student.Name} ({student.Group})");
                    }
                }
            }
        }

        private void AddRandomParticipants(Event newEvent, List<string> groups, int studentsPerGroup)
        {
            foreach (string group in groups)
            {
                // Получаем студентов из группы которые еще не участвуют
                List<Student> groupStudents = new List<Student>();
                foreach (Student student in students)
                {
                    if (student.Group == group && !newEvent.Participants.Contains(student))
                    {
                        groupStudents.Add(student);
                    }
                }

                // Считаем сколько уже добавлено из этой группы
                int alreadyAdded = 0;
                foreach (Student participant in newEvent.Participants)
                {
                    if (participant.Group == group)
                    {
                        alreadyAdded++;
                    }
                }

                int needed = studentsPerGroup - alreadyAdded;

                if (needed > 0 && groupStudents.Count > 0)
                {
                    // Сортируем по количеству участий
                    groupStudents.Sort(CompareStudentsByParticipation);

                    for (int i = 0; i < needed && i < groupStudents.Count; i++)
                    {
                        Student student = groupStudents[i];
                        newEvent.Participants.Add(student);
                        student.EventsParticipated++;
                        Console.WriteLine($"Добавлен через розыгрыш: {student.Name} ({student.Group}) - участвовал {student.EventsParticipated - 1} раз");
                    }
                }
            }
        }

        // Метод для сравнения студентов по количеству участий
        private static int CompareStudentsByParticipation(Student student1, Student student2)
        {
            return student1.EventsParticipated.CompareTo(student2.EventsParticipated);
        }

        private void SaveEventToFile(Event eventObj)
        {
            try
            {
                string filename = "events.txt";
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), filename);

                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine($"Дата: {eventObj.Date:dd.MM.yyyy}; Мероприятие: {eventObj.Name}; Участников с группы: {eventObj.StudentsPerGroup}");
                    writer.WriteLine("Участники:");

                    foreach (var participant in eventObj.Participants)
                    {
                        writer.WriteLine($"  - {participant.Name} ({participant.Group})");
                    }
                    writer.WriteLine(new string('-', 50));
                    writer.WriteLine();
                }

                Console.WriteLine($"Информация о мероприятии сохранена в файл {filename}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении мероприятия: {ex.Message}");
            }
        }

        public void DisplayStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Нет загруженных студентов");
                return;
            }

            Console.WriteLine("\nСписок студентов:");
            foreach (var student in students)
            {
                string wants = student.WantsToParticipate ? "желает" : "не желает";
                Console.WriteLine($"{student.Name} | Группа: {student.Group} | {wants} участвовать | Участий: {student.EventsParticipated}");
            }
        }

        public void SetStudentWillingness(string studentName, bool wantsToParticipate)
        {
            Student foundStudent = null;
            foreach (Student student in students)
            {
                if (student.Name.Equals(studentName, StringComparison.OrdinalIgnoreCase))
                {
                    foundStudent = student;
                    break;
                }
            }

            if (foundStudent != null)
            {
                foundStudent.WantsToParticipate = wantsToParticipate;
                Console.WriteLine($"Студент {studentName} теперь {(wantsToParticipate ? "желает" : "не желает")} участвовать");
            }
            else
            {
                Console.WriteLine($"Студент {studentName} не найден");
            }
        }
    }
}