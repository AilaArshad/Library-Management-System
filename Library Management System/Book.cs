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
        private int libraryCode;
        private string category;
        private string status;
        private DateTime issueDate;

        public string Title
        {
            get => title;
            set => title = value;
        }
        public DateTime IssueDate
        {
            get => issueDate;
            set => issueDate = value;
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
        public int LibraryCode
        {
            get => libraryCode;
            set => libraryCode = value;
        }
        public string Category
        {
            get => category;
            set => category = value;
        }
        public string Status
        {
            get => status;
            set => status = value;
        }

        public bool CheckAvailability()
        {
            return Status == "Available";
        }

        public void MarkIssued()
        {
            Status = "Issued";
        }
        public void MarkReturned()
        {
            Status = "Available";
        }
        public void MarkLost()
        {
            Status = "Lost";
        }
    }
}
