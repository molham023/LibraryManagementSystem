using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem
{
    class Program
    {
        static List<Book> books = new List<Book>();

        static List<BorrowRecord> borrowRecords =
            new List<BorrowRecord>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== LIBRARY MANAGEMENT SYSTEM ===");

                Console.WriteLine("1. Add New Book");
                Console.WriteLine("2. Show All Books");
                Console.WriteLine("3. Search Book");
                Console.WriteLine("4. Update Book");
                Console.WriteLine("5. Remove Book");
                Console.WriteLine("6. Borrow Book");
                Console.WriteLine("7. Return Book");
                Console.WriteLine("8. Show Available Books");
                Console.WriteLine("9. Show Borrowed Books");
                Console.WriteLine("10. Show Report");
                Console.WriteLine("11. Exit");

                Console.Write("Enter Your Choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddBook();
                        break;

                    case "2":
                        ShowAllBooks();
                        break;

                    case "3":
                        SearchBook();
                        break;

                    case "4":
                        UpdateBook();
                        break;

                    case "5":
                        RemoveBook();
                        break;

                    case "6":
                        BorrowBook();
                        break;

                    case "7":
                        ReturnBook();
                        break;

                    case "8":
                        ShowAvailableBooks();
                        break;

                    case "9":
                        ShowBorrowedBooks();
                        break;

                    case "10":
                        ShowReport();
                        break;

                    case "11":
                        running = false;
                        Console.WriteLine(">> Program Closed.");
                        break;

                    default:
                        Console.WriteLine(">> Invalid Choice.");
                        break;
                }
            }
        }

        static void AddBook()
        {
            Console.WriteLine("\n--- Add New Book ---");

            int id;

            while (true)
            {
                Console.Write("Enter Book ID: ");

                if (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.WriteLine(">> Please Enter A Valid ID.");
                    continue;
                }

                if (books.Exists(b => b.Id == id))
                {
                    Console.WriteLine(">> Book ID Already Exists.");
                    continue;
                }

                break;
            }

            string title = "";

            while (string.IsNullOrWhiteSpace(title))
            {
                Console.Write("Enter Title: ");
                title = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(title))
                {
                    Console.WriteLine(">> Please Enter A Valid Title.");
                }
            }

            string author = "";

            while (string.IsNullOrWhiteSpace(author))
            {
                Console.Write("Enter Author: ");
                author = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(author))
                {
                    Console.WriteLine(">> Please Enter A Valid Author.");
                }
            }

            string category = "";

            while (string.IsNullOrWhiteSpace(category))
            {
                Console.Write("Enter Category: ");
                category = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(category))
                {
                    Console.WriteLine(">> Please Enter A Valid Category.");
                }
            }

            int year;

            while (true)
            {
                Console.Write("Enter Publish Year: ");

                if (!int.TryParse(Console.ReadLine(), out year))
                {
                    Console.WriteLine(">> Please Enter A Valid Year.");
                    continue;
                }

                if (year < 1800 ||
                    year > DateTime.Now.Year)
                {
                    Console.WriteLine(">> Year Is Out Of Range.");
                    continue;
                }

                break;
            }

            Book book =
                new Book(id,
                         title,
                         author,
                         category,
                         year);

            books.Add(book);

            Console.WriteLine(
                ">> Book Added Successfully.");
        }

        static void ShowAllBooks()
        {
            Console.WriteLine(
                "\n--- All Books ---");

            if (books.Count == 0)
            {
                Console.WriteLine(
                    ">> No Books Found.");
                return;
            }

            foreach (Book book in books)
            {
                Console.WriteLine(
                    $"ID: {book.Id} | " +
                    $"Title: {book.Title} | " +
                    $"Author: {book.Author} | " +
                    $"Category: {book.Category} | " +
                    $"Year: {book.PublishYear} | " +
                    $"Available: {book.IsAvailable}");
            }
        }

        static void SearchBook()
        {
            Console.WriteLine(
                "\n--- Search Book ---");

            Console.Write(
                "Enter Keyword: ");

            string keyword =
                Console.ReadLine().ToLower();

            var result =
                books.Where(b =>
                    b.Title.ToLower()
                        .Contains(keyword)
                    ||
                    b.Author.ToLower()
                        .Contains(keyword)
                    ||
                    b.Category.ToLower()
                        .Contains(keyword))
                .ToList();

            if (result.Count == 0)
            {
                Console.WriteLine(
                    ">> No Books Found.");
                return;
            }

            foreach (Book book in result)
            {
                Console.WriteLine(
                    $"{book.Id} - " +
                    $"{book.Title}");
            }
        }

        static void UpdateBook()
        {
            Console.WriteLine(
                "\n--- Update Book ---");
            int id;

            while (true)
            {
                Console.Write("Enter Book ID: ");

                if (!int.TryParse(
                    Console.ReadLine(),
                    out id))
                {
                    Console.WriteLine(
                        ">> Please Enter A Valid ID.");
                    continue;
                }

                break;
            }

            Book book =
                books.Find(b => b.Id == id);

            if (book == null)
            {
                Console.WriteLine(
                    ">> Book Not Found.");
                return;
            }

            string title = "";

            while (string.IsNullOrWhiteSpace(title))
            {
                Console.Write(
                    "Enter New Title: ");

                title = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(title))
                {
                    Console.WriteLine(
                        ">> Please Enter A Valid Title.");
                }
            }

            string author = "";

            while (string.IsNullOrWhiteSpace(author))
            {
                Console.Write(
                    "Enter New Author: ");

                author = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(author))
                {
                    Console.WriteLine(
                        ">> Please Enter A Valid Author.");
                }
            }

            string category = "";

            while (string.IsNullOrWhiteSpace(category))
            {
                Console.Write(
                    "Enter New Category: ");

                category = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(category))
                {
                    Console.WriteLine(
                        ">> Please Enter A Valid Category.");
                }
            }

            int year;

            while (true)
            {
                Console.Write(
                    "Enter New Publish Year: ");

                if (!int.TryParse(
                    Console.ReadLine(),
                    out year))
                {
                    Console.WriteLine(
                        ">> Please Enter A Valid Year.");
                    continue;
                }

                if (year < 1800 ||
                    year > DateTime.Now.Year)
                {
                    Console.WriteLine(
                        ">> Year Is Out Of Range.");
                    continue;
                }

                break;
            }

            book.Title = title;
            book.Author = author;
            book.Category = category;
            book.PublishYear = year;

            Console.WriteLine(
                ">> Book Updated Successfully.");
        }

        static void RemoveBook()
        {
            Console.WriteLine(
                "\n--- Remove Book ---");

            Console.Write(
                "Enter Book ID: ");

            int id;

            if (!int.TryParse(
                Console.ReadLine(),
                out id))
            {
                Console.WriteLine(
                    ">> Invalid ID.");
                return;
            }

            Book book =
                books.Find(b => b.Id == id);

            if (book == null)
            {
                Console.WriteLine(
                    ">> Book Not Found.");
                return;
            }

            if (!book.IsAvailable)
            {
                Console.WriteLine(
                    ">> Cannot Remove Borrowed Book.");
                return;
            }

            books.Remove(book);

            Console.WriteLine(
                ">> Book Removed Successfully.");
        }

        static void BorrowBook()
        {
            Console.WriteLine(
                "\n--- Borrow Book ---");

            Console.Write(
                "Enter Book ID: ");

            int id;

            if (!int.TryParse(
                Console.ReadLine(),
                out id))
            {
                Console.WriteLine(
                    ">> Invalid ID.");
                return;
            }

            Book book =
                books.Find(b => b.Id == id);

            if (book == null)
            {
                Console.WriteLine(
                    ">> Book Not Found.");
                return;
            }

            if (!book.IsAvailable)
            {
                Console.WriteLine(
                    ">> Book Already Borrowed.");
                return;
            }

            string borrower = "";

            while (string.IsNullOrWhiteSpace(borrower))
            {
                Console.Write(
                    "Enter Borrower Name: ");

                borrower =
                    Console.ReadLine();

                if (string.IsNullOrWhiteSpace(
                    borrower))
                {
                    Console.WriteLine(
                        ">> Please Enter A Valid Name.");
                }
            }

            BorrowRecord record =
                new BorrowRecord(
                    id,
                    borrower);

            borrowRecords.Add(record);

            book.IsAvailable = false;

            Console.WriteLine(
                ">> Book Borrowed Successfully.");
        }

        static void ReturnBook()
        {
            Console.WriteLine(
                "\n--- Return Book ---");

            Console.Write(
                "Enter Book ID: ");

            int id;

            if (!int.TryParse(
                Console.ReadLine(),
                out id))
            {
                Console.WriteLine(
                    ">> Invalid ID.");
                return;
            }

            Book book =
                books.Find(b => b.Id == id);

            if (book == null)
            {
                Console.WriteLine(
                    ">> Book Not Found.");
                return;
            }

            if (book.IsAvailable)
            {
                Console.WriteLine(
                    ">> This Book Is Not Borrowed.");
                return;
            }

            BorrowRecord record =
                borrowRecords.LastOrDefault(
                    r =>
                    r.BookId == id
                    &&
                    r.ReturnDate == null);

            if (record != null)
            {
                record.ReturnDate =
                    DateTime.Now;
            }

            book.IsAvailable = true;

            Console.WriteLine(
                ">> Book Returned Successfully.");
        }

        static void ShowAvailableBooks()
        {
            Console.WriteLine(
                "\n--- Available Books ---");

            var result =
                books.Where(
                    b => b.IsAvailable)
                .ToList();

            if (result.Count == 0)
            {
                Console.WriteLine(
                    ">> No Available Books.");
                return;
            }

            foreach (Book book in result)
            {
                Console.WriteLine(
                    $"{book.Id} - {book.Title}");
            }
        }

        static void ShowBorrowedBooks()
        {
            Console.WriteLine(
                "\n--- Borrowed Books ---");

            var result =
                books.Where(
                    b => !b.IsAvailable)
                .ToList();

            if (result.Count == 0)
            {
                Console.WriteLine(
                    ">> No Borrowed Books.");
                return;
            }

            foreach (Book book in result)
            {
                Console.WriteLine(
                    $"{book.Id} - {book.Title}");
            }
        }

        static void ShowReport()
        {
            Console.WriteLine(
                "\n--- Library Report ---");

            int totalBooks =
                books.Count;

            int availableBooks =
                books.Count(
                    b => b.IsAvailable);

            int borrowedBooks =
                books.Count(
                    b => !b.IsAvailable);

            Console.WriteLine(
                $"Total Books : {totalBooks}");

            Console.WriteLine(
                $"Available Books : {availableBooks}");

            Console.WriteLine(
                $"Borrowed Books : {borrowedBooks}");
        }
    }
}