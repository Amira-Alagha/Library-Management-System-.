using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Task__C__.Models
{
    internal class Member
    {
        public Member(int memberId, string name )
        {
            MemberId = memberId;
            Name = name;
            BorrowedBooks = new List<Book>();
        }
        public  int MemberId { set; get; }
      public string Name { set; get; }
      public List<Book> BorrowedBooks { set; get; }
        public bool BorrowBook(Book book)
        {
            if(book.IsAvailable)
            {
                BorrowedBooks.Add(book);
                book.IsAvailable = false;
                return true;
            }
            return false;

        }
        public string PrintDetails()
        {
            string borrowedBooksDetails = "";
            foreach (Book book in BorrowedBooks)
            {
                borrowedBooksDetails += book.Title + "\n";

            }
            return $"Member ID: {MemberId}, Name: {Name}, Borrowed Books: {borrowedBooksDetails}";
        }
    }
}
