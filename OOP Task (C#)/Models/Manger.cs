using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Task__C__.Models
{
    internal class Manger
    {
        public Manger()
        {
            Books = new List<Book>();
            Members = new List<Member>();
            Librarians = new List<Librarian>();

        }
        public List<Book> Books { set; get; }
        public List<Member> Members { set; get; }
        public List<Librarian> Librarians { set; get; } 
        public bool AddBook(Book book)
        {
            if (book == null)
            {
                return false;
            }
            foreach (var b in Books)
            {
                if (b.BookId == book.BookId)
                {
                    return false;
                }
            }
            Books.Add(book);
            return true;
        }
        public bool AddMember(Member member)
        {
            if(member == null)
            {
                return false;
            }
            foreach (var m in Members)
            {
                if (m.MemberId == member.MemberId)
                {
                    return false;
                }
            }
            Members.Add(member);
            return true;
        }
        public bool AddLibrarian(Librarian librarian)
        {
            if (librarian ==null)
            {
                return false;
            }
            foreach (var l in Librarians)
            {
                if (l.LibrarianId == librarian.LibrarianId)
                {
                    return false;
                }
            }
            Librarians.Add(librarian);
            return true;
        }
        public Book FindBook(int bookId)
        {
            foreach(var book in Books)
                if (book.BookId == bookId)
                {
                    return book;
                }
            return null;



        }
        public Member FindMember(int memberId)
        {
            foreach (var member in Members)
                if (member.MemberId == memberId)
                {
                    return member;
                }
            return null;    
        }
        public Librarian FindLibrarian(int librarianId)
        {
            foreach(var librarian in Librarians)
                if (librarian.LibrarianId == librarianId)
                {
                    return librarian;
                }
            return null;
        }
        public bool BorrowBookForMember(int memberId, int bookId)
        {
            Member member = FindMember(memberId);
            Book book = FindBook(bookId);
            if(member == null || book == null)
            {
                return false;
            }
            if(book.IsAvailable)
            {
                member.BorrowedBooks.Add(book);
                book.IsAvailable = false;
                return true;
            }
            return false;
        }
    }
}
