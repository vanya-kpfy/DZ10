using System;
using System.Collections.Generic;

namespace DZ10.ZADANIE_2
{
    public class EventTracker
    {
        private List<Person> people;
        private List<string> availableEvents;
        public EventTracker()
        {
            people = new List<Person>();
            availableEvents = new List<string>();
            InitializePeople();
            InitializeEvents();
        }
        private void InitializePeople()
        {
            people.Add(new Person("Анна", "сериалы"));
            people.Add(new Person("Дмитрий", "концерты"));
            people.Add(new Person("Сергей", "игры"));
            people.Add(new Person("Мария", "книги"));
            people.Add(new Person("Алексей", "фильмы"));
        }
        private void InitializeEvents()
        {
            availableEvents.Add("выход нового сезона сериала Игра престолов");
            availableEvents.Add("концерт группы Сплин в Москве");
            availableEvents.Add("выход новой игры Cyberpunk 2077");
            availableEvents.Add("выход новой книги Стивена Кинга");
            availableEvents.Add("премьера фильма Мстители");
            availableEvents.Add("фестиваль комиксов");
            availableEvents.Add("выставка современного искусства");
        }
        public void ShowAvailableEvents()
        {
            Console.WriteLine("\nДоступные события:");
            for (int i = 0; i < availableEvents.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableEvents[i]}");
            }
        }
        public void ProcessEvent(string eventName)
        {
            Console.WriteLine($"\nСобытие: {eventName}");
            Console.WriteLine("Реакции людей:");

            bool someoneInterested = false;

            foreach (Person person in people)
            {
                if (eventName.ToLower().Contains(person.Hobby.ToLower()))
                {
                    person.ReactToEvent(eventName);
                    someoneInterested = true;
                }
            }
            if (!someoneInterested)
            {
                Console.WriteLine("Никто не проявил интереса к этому событию.");
            }
        }
        public void ShowAllPeople()
        {
            Console.WriteLine("\nВсе люди и их увлечения:");
            foreach (Person person in people)
            {
                Console.WriteLine($"{person.Name} - увлекается {person.Hobby}");
            }
        }
    }
}