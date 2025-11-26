using System;

namespace DZ10.ZADANIE_2
{
    public class Person
    {
        public string Name { get; set; }
        public string Hobby { get; set; }

        public Person(string name, string hobby)
        {
            Name = name;
            Hobby = hobby;
        }
        public void ReactToEvent(string eventName)
        {
            if (eventName.ToLower().Contains(Hobby.ToLower()))
            {
                Console.WriteLine($"{Name} ({Hobby}): 'Ура! Наконец-то {eventName}! Я так этого ждал(а)!'");
            }
            else
            {
                Console.WriteLine($"{Name} ({Hobby}): '{eventName}... Мне не интересно.'");
            }
        }
    }
}