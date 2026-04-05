using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Book : ILibraryItem
    {
        private string title;
        private string author;
        private string isbn;
        private string category;
        private string status;

        public Book()
        {
            status = "Available";
            IssueDate = null;
        }

        public string Title
        {
            get => title;
            set => title = value;
        }

        public string Author
        {
            get => author;
            set => author = value;
        }

        public string ISBN
        {
            get => isbn;
            set => isbn = value;
        }

        public string Category
        {
            get => category;
            set => category = value;
        }

        public string Status
        {
            get => status;
            private set => status = value;
        }

        public DateTime? IssueDate
        {
            get;
            private set;
        }

        public bool CheckAvailability()
        {
            return Status == "Available";
        }

        public void MarkIssued()
        {
            Status = "Issued";
            IssueDate = DateTime.Now;
        }

        public void MarkReturned()
        {
            Status = "Available";
            IssueDate = null;
        }

        public void MarkLost()
        {
            Status = "Lost";
            IssueDate = null;
        }
    }
}