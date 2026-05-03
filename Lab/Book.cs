using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryCatalog.Models
{
    public class Book
    {
        private string _isbn;
        private string _title;
        private string _author;
        private int _yearPublished;
        private int _copiesAvailable;

        
        public string ISBN { get => _isbn; set => _isbn = value; }
        public string Title { get => _title; set => _title = value; }
        public string Author { get => _author; set => _author = value; }

        public int YearPublished
        {
            get => _yearPublished;
            set
            {
            
                if (value < 1450 || value > DateTime.Now.Year)
                    _yearPublished = 1450;
                else
                    _yearPublished = value;
            }
        }

        public int CopiesAvailable
        {
            get => _copiesAvailable;
            set => _copiesAvailable = (value < 0) ? 0 : value; 
        }

        
        public Book()
        {
            ISBN = "000-0000000000";
            Title = "Untitled";
            Author = "Unknown";
            YearPublished = 1450;
            CopiesAvailable = 0;
        }

       
        public Book(string isbn, string title, string author) : this()
        {
            ISBN = isbn;
            Title = title;
            Author = author;
        }

      
        public Book(string isbn, string title, string author, int year, int copies)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            YearPublished = year;
            CopiesAvailable = copies;
        }

      
        public string GetDetails()
        {
            return $"ISBN: {ISBN}\r\n" +
                   $"Title: {Title}\r\n" +
                   $"Author: {Author}\r\n" +
                   $"Year: {YearPublished}\r\n" +
                   $"Copies: {CopiesAvailable}";
        }

       
        public bool BorrowCopy()
        {
            if (CopiesAvailable > 0)
            {
                CopiesAvailable--;
                return true;
            }
            return false;
        }

      
        public void ReturnCopy()
        {
            CopiesAvailable++;
        }
    }
}
  