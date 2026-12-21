using BookLibrary;

List<Book> books = new List<Book>();
while (true)
{
    Console.WriteLine("1 Add Book");
    Console.WriteLine("2 Show all Books");
    Console.WriteLine("3 Lend Book");
    Console.WriteLine("4 Return Book");
    Console.WriteLine("5 edit Book");
    Console.WriteLine("6 Delete Book");
    Console.WriteLine("0 Exit");
    string input = Console.ReadLine();
    if (input == "0") break;
    if (input == "1")
    {
        Console.WriteLine("what would you like to add?");
        string name = Console.ReadLine();
        Console.WriteLine("Book Author?");
        string author = Console.ReadLine();
        books.Add(new Book {Name = name, Author = author });
    }
    else if (input == "2")
    {
        foreach (Book book in books)
        {
            Console.WriteLine($"{book.Name} by {book.Author} - {(book.IsAvailable ? "Availabe" : "lent")}");
        }
    }
    else if (input == "3")
    {
        Console.WriteLine("what book would you like to lend?");
        string bookName = Console.ReadLine();
        var book = books.FirstOrDefault(b => b.Name.Equals(bookName, StringComparison.OrdinalIgnoreCase));
        if (book != null)
        {
            book.IsAvailable = false;
        }
        else
        {
            Console.WriteLine("book not found");
        }
    }
    else if (input == "4") {
        Console.WriteLine("what book would you like to return?");
        string bookName = Console.ReadLine();
        var book = books.FirstOrDefault(b => b.Name.Equals(bookName, StringComparison.OrdinalIgnoreCase));
        if (book != null)
        {
            book.IsAvailable = true;
        }
        else {
            Console.WriteLine("This book isn't from our library.");
        }
    }
    else if (input == "5")
    {
        Console.WriteLine("what book would you like to edit?");
        string bookName = Console.ReadLine();
        var book = books.FirstOrDefault(b => b.Name.Equals(bookName, StringComparison.OrdinalIgnoreCase));
        if (book != null)
        {
            Console.WriteLine("1 change book name");
            Console.WriteLine("2 change author");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                Console.WriteLine("what is the new name?");
                string newName = Console.ReadLine();
                book.Name = newName;
            }
            else if (choice == "2")
            {
                Console.WriteLine("what is the new author?");
                string newAuthor = Console.ReadLine();
                book.Author = newAuthor;
            }
        }
        else
        {
            Console.WriteLine("This book isn't from our library.");
        }
    }
    else if (input == "6")
    {
        Console.WriteLine("what book would you like to delete?");
        string bookName = Console.ReadLine();
        var book = books.FirstOrDefault(b => b.Name.Equals(bookName, StringComparison.OrdinalIgnoreCase));
        if (book != null)
        {
            books.Remove(book);
        }
        else
        {
            Console.WriteLine("This book isn't from our library.");
        }
    }
}