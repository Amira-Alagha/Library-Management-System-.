using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Task__C__.Models
{
    internal class Book(int bookId, string title, string author, bool isAvailable)
    {
        public int BookId { set; get; } = bookId;
        public string Title { set; get; } = title;
        public string Author { set; get; } = author;
        public bool IsAvailable { set; get; } = isAvailable;
        public string PrintDetails()
        {
            return $"Book ID: {BookId}, Title: {Title}, Author: {Author}, Available: {IsAvailable}";
        }
    }
}
