using System;

namespace TumakovLabs
{
    public delegate int BookComparisonDelegate(Book book1, Book book2);

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }

        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }

        public override string ToString()
        {
            return $"Книга '{Title}' автора {Author}, издатель {Publisher}";
        }
    }
}
