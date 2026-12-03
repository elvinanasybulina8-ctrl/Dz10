using System;

namespace TumakovLabs
{
    public class Library
    {
        private Book[] books;

        public Library(Book[] initialBooks)
        {
            if (initialBooks == null)
            {
                throw new ArgumentNullException(nameof(initialBooks));
            }
            books = initialBooks;
        }

        public Book[] GetAllBooks()
        {
            return books;
        }

        public void Sort(BookComparisonDelegate comparison)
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

        public static int CompareByTitle(Book book1, Book book2)
        {
            return string.Compare(book1.Title, book2.Title, StringComparison.OrdinalIgnoreCase);
        }

        public static int CompareByAuthor(Book book1, Book book2)
        {
            return string.Compare(book1.Author, book2.Author, StringComparison.OrdinalIgnoreCase);
        }

        public static int CompareByPublisher(Book book1, Book book2)
        {
            return string.Compare(book1.Publisher, book2.Publisher, StringComparison.OrdinalIgnoreCase);
        }
    }
}
