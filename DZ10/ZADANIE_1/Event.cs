using System;
using System.Collections.Generic;

namespace DZ10.ZADANIE_1
{
    public class Event
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public int StudentsPerGroup { get; set; }
        public List<Student> Participants { get; set; }

        public Event(string name, DateTime date, int studentsPerGroup)
        {
            Name = name;
            Date = date;
            StudentsPerGroup = studentsPerGroup;
            Participants = new List<Student>();
        }

        public override string ToString()
        {
            return $"{Date:dd.MM.yyyy} - {Name} (по {StudentsPerGroup} с группы)";
        }
    }
}