using System;

namespace DZ10.ZADANIE_1
{
    public class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public int EventsParticipated { get; set; }
        public bool WantsToParticipate { get; set; }

        public Student(string name, string group)
        {
            Name = name;
            Group = group;
            EventsParticipated = 0;
            WantsToParticipate = false;
        }

        public override string ToString()
        {
            return $"{Name} ({Group}) - Участий: {EventsParticipated}";
        }
    }
}