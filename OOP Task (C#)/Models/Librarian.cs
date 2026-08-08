using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Task__C__.Models
{
    internal class Librarian
    {
        public Librarian(int librarianId, string name, string department)
        {
            LibrarianId = librarianId;
            Name = name;
            Department = department;
        }
        public int LibrarianId { set; get; }
        public string Name { set; get; }
        public string Department { set; get; }
       public string PrintDetails()
        {
            return $"Librarian ID: {LibrarianId}, Name: {Name}, Department: {Department}";
        }
    }
}
