using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public abstract class User
    {
        private int accountNumber;
        private string name;
        private double fine;
        private List<Book> issuedBooks = new List<Book>();

        public int AccountNumber
        {
            get => accountNumber;
            set => accountNumber = value;
        }

        public string Name
        {
            get => name;
            set => name = value;
        }

        public double Fine
        {
            get => fine;
            set
            {
                if (value < 0) fine = 0;
                else fine = value;
            }
        }

        public List<Book> IssuedBooks
        {
            get => issuedBooks;
        }

        public abstract int CalculateReturnDate();

        public abstract int MaxBooksAllowed { get; }

        public bool CanIssueMoreBooks()
        {
            return IssuedBooks.Count < MaxBooksAllowed;
        }

        public void CalculateFine()
        {
            double totalFine = 0;

            foreach (var book in IssuedBooks)
            {
                if (book.IssueDate.HasValue)
                {
                    int daysPassed = (DateTime.Now - book.IssueDate.Value).Days;
                    int lateDays = daysPassed - CalculateReturnDate();
                    if (lateDays > 0)
                    {
                        totalFine += lateDays * 10; 
                    }
                }
            }

            Fine = totalFine;
        }

        public void ClearFine()
        {
            Fine = 0;
        }

    }
}
