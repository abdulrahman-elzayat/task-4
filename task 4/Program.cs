namespace task_4
{
    class Book
    {
        public string id;
        public string title;
        public string author;
        public bool available;

        public Book(string id, string title, string author, bool available)
        {
            this.id = id;
            this.title = title;
            this.author = author;
            this.available = available;
        }

        public bool available_ty()
        {
            return this.available;
        }
    }

    class Library
    {
        public List<Book> books_list = new List<Book>();

        public void add_books()
        {
            Console.Write("Enter ID: ");
            string id = Console.ReadLine();
            Console.Write("Enter Title: ");
            string title = Console.ReadLine();
            Console.Write("Enter Author: ");
            string author = Console.ReadLine();

            Book b = new Book(id, title, author, true);
            books_list.Add(b);
            Console.WriteLine("Book added successfully!");
        }

        public void search_book()
        {
            Console.Write("Enter title to search: ");
            string s = Console.ReadLine();

            if (books_list.Count > 0 && books_list[0].title == s)
            {
                Console.WriteLine("Book Found!");
            }
            else
            {
                Console.WriteLine("Not found!");
            }
        }

        public void borrow_book()
        {
            Console.Write("Enter title to borrow: ");
            string s = Console.ReadLine();

            if (books_list.Count > 0 && books_list[0].title == s)
            {
                if (books_list[0].available_ty())
                {
                    books_list[0].available = false;
                    Console.WriteLine("Book borrowed.");
                }
                else
                {
                    Console.WriteLine("Already borrowed.");
                }
            }
            else
            {
                Console.WriteLine("Book not found.");
            }
        }

        public void return_book()
        {
            Console.Write("Enter title to return: ");
            string s = Console.ReadLine();

            if (books_list.Count > 0 && books_list[0].title == s)
            {
                books_list[0].available = true;
                Console.WriteLine("Book returned.");
            }
            else
            {
                Console.WriteLine("Book not found.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Library myLib = new Library();

            myLib.add_books();
            Console.WriteLine("----------");
            myLib.search_book();
            Console.WriteLine("----------");
            myLib.borrow_book();
            Console.WriteLine("----------");
            myLib.return_book();

            Console.ReadKey();
        }
    }
}
