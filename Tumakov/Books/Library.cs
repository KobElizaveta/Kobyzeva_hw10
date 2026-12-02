namespace Tumakov.Books
{
    public class Library
    {
        private List<Book> _books;
        public Library()
        {
            _books = new List<Book>();
        }

        public delegate int BookComparison(Book book1, Book book2);

        public int CompareByTitle(Book book1, Book book2)
        {
            return string.Compare(book1.Title, book2.Title);
        }

        public int CompareByAuthor(Book book1, Book book2)
        {
            return string.Compare(book1.Author, book2.Author);
        }

        public int CompareByPublisher(Book book1, Book book2)
        {
            return string.Compare(book1.Publisher, book2.Publisher);
        }

        public void AddBooks(params List<Book> books)
        {
            foreach(Book book in books)
            {
                _books.Add(book);
            }
        }

        public void Sort(BookComparison comparison)
        {
            _books.Sort(new Comparison<Book>(comparison));
        }

        public void Print()
        {
            foreach(Book book in _books)
            {
                Console.WriteLine(book.PrintBook());
            }
        }
    }
}
