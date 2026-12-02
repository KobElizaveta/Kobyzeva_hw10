namespace Tumakov.Books
{
    public class Test
    {
        public static void Tests()
        {
            var library = new Library();
            library.AddBooks(
                new Book("Евгений Онегин", "Пушкин А.С.", "Азбука"),
                new Book("Капитанская дочка", "Пушкин А.С.", "АСТ"),
                new Book("Герой нашего времени", "Лермонтов М.Ю.", "Эксмо"),
                new Book("Отцы и дети", "Тургенев И.С.", "Издательство лучших"),
                new Book("Белые ночи", "Достоевский Ф.М.", "Крутое издательство")
                );
            Console.WriteLine("Исходный список: ");
            library.Print();

            Console.WriteLine();
            library.Sort(library.CompareByTitle);
            Console.WriteLine("Отсортированный по названию: ");
            Console.WriteLine();
            library.Print();
            Console.WriteLine();

            library.Sort(library.CompareByAuthor);
            Console.WriteLine("Отсортированный по атвору: ");
            Console.WriteLine();
            library.Print();
            Console.WriteLine();
        }
    }
}
