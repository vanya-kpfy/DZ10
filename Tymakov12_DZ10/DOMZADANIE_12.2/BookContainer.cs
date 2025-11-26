using System;

namespace Tymakov12_DZ10.DOMZADANIE_12._2
{
    public class BookContainer
    {
        private Book[] books;

        // Делегат для сравнения книг
        public delegate int BookComparison(Book book1, Book book2);

        public BookContainer(Book[] bookArray)
        {
            books = bookArray;
        }

        // Метод сортировки с делегатом (КАК НА ПАРЕ ТЕХНОЛОГИИ ПРОГРАММИРОВАНИЯ, ГДЕ МЫ ЗАПОМИНАЕМ ИНДЕКС)
        public void SortBooks(BookComparison comparison)
        {
            for (int i = 0; i < books.Length - 1; i++)
            {
                for (int j = 0; j < books.Length - i - 1; j++)
                {
                    if (comparison(books[j], books[j + 1]) > 0)
                    {
                        Book temp = books[j];
                        books[j] = books[j + 1];
                        books[j + 1] = temp;
                    }
                }
            }
        }
        public void PrintBooks()
        {
            foreach (Book book in books)
            {
                Console.WriteLine(book);
            }
        }
    }
}