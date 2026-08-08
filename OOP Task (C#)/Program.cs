namespace OOP_Task__C__
{
    using OOP_Task__C__.Models;
    internal class Program
    {
        static void Main(string[] args)
        {
            string input ="";
            Manger manger = new Manger();
            while (input != "10")
            {
                Console.WriteLine("Press 1 to add a book ");
                Console.WriteLine("Press 2 to add a member ");
                Console.WriteLine("Press 3 to add a librarian ");
                Console.WriteLine("Press 4 to borrow a book ");
                Console.WriteLine("Press 5 to show all books");
                Console.WriteLine("Press 6 to show all members");
                Console.WriteLine("Press 7 to show all librarians");
                Console.WriteLine("Press 8 to find a book by id");
                Console.WriteLine("Press 9 to find a member by id");
                Console.WriteLine("Press 10 to exit");
                input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        Console.WriteLine("Enter book id: ");
                        int bookId = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter book title: ");
                        string bookTitle = Console.ReadLine();
                        Console.WriteLine("Enter book author: ");
                        string bookAuthor = Console.ReadLine();
                        Book book = new Book(bookId, bookTitle, bookAuthor , true);
                        
                        if(manger.AddBook(book))
                        {
                            Console.WriteLine("Book added successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to add book.");
                        }
                        break;
                    case "2":
                        Console.WriteLine("Enter member id: ");
                        int memberId = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter member name: ");
                        string memberName = Console.ReadLine();
                        Member member = new Member(memberId, memberName);
                        
                        if(manger.AddMember(member))
                        {
                            Console.WriteLine("Member added successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to add member.");
                        }
                        break;
                    case "3":
                        Console.WriteLine("Enter librarian id: ");
                        int librarianId = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter librarian name: ");
                        string librarianName = Console.ReadLine();
                        Console.WriteLine("Enter librarian department: ");
                        string librarianDepartment = Console.ReadLine();
                        Librarian librarian = new Librarian(librarianId, librarianName , librarianDepartment);
                        
                        if (manger.AddLibrarian(librarian))
                        {
                            Console.WriteLine("Librarian added successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to add librarian.");
                        }
                        break;
                    case "4":
                        Console.WriteLine("Enter member id: ");
                        int memberIdToBorrow = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter book id: ");
                        int bookIdToBorrow = int.Parse(Console.ReadLine());
                        if (manger.BorrowBookForMember(memberIdToBorrow, bookIdToBorrow))
                        {
                            Console.WriteLine("Book borrowed successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to borrow book.");
                        }
                        break;
                    case "5":
                        Console.WriteLine("All books:");
                        foreach (var b in manger.Books)
                        {
                            Console.WriteLine(b.PrintDetails());
                        }
                        break;
                    case "6":
                        Console.WriteLine("All members:");
                        foreach (var m in manger.Members)
                        {
                            Console.WriteLine(m.PrintDetails());
                        }
                        break;
                    case "7":
                        Console.WriteLine("All librarians:");
                        foreach (var l in manger.Librarians)
                        {
                            Console.WriteLine(l.PrintDetails());
                        }
                        break;
                    case "8":
                        Console.WriteLine("Enter book id to find: ");
                        int bookIdToFind = int.Parse(Console.ReadLine());
                        Book foundBook = manger.FindBook(bookIdToFind);
                        if (foundBook != null)
                        {
                            Console.WriteLine(foundBook.PrintDetails());
                        }
                        else
                        {
                            Console.WriteLine("Book not found.");
                        }
                        break;
                    case "9":
                        Console.WriteLine("Enter member id to find: ");
                        int memberIdToFind = int.Parse(Console.ReadLine());
                        Member foundMember = manger.FindMember(memberIdToFind);
                        if (foundMember != null)
                        {
                            Console.WriteLine(foundMember.PrintDetails());
                        }
                        else
                        {
                            Console.WriteLine("Member not found.");
                        }
                        break;
                    case "10":
                        Console.WriteLine("Exiting...");
                        break;



                }

            }

        }
    }
}
