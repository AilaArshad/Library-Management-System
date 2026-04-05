using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Library
    {
        private List<Book> books;
        private List<User> users;

        public Library()
        {
            books = new List<Book>();
            users = new List<User>();
        }

        public Book SearchItem(string isbn)
        {
            return books.FirstOrDefault(b => b.ISBN == isbn);
        }

        public void IssueBook(User user, Book book)
        {
            if (book.CheckAvailability() && user.CanIssueMoreBooks())
            {
                book.MarkIssued();
                user.IssuedBooks.Add(book);
                Console.WriteLine($"Book '{book.Title}' issued to {user.Name}.");
            }
        }

        public void ReturnBook(User user, Book book)
        {
            if (user.IssuedBooks.Contains(book))
            {
                book.MarkReturned();
                user.IssuedBooks.Remove(book);
                user.CalculateFine();
                Console.WriteLine($"Book '{book.Title}' returned by {user.Name}.");
            }
        }

        public void ReissueBook(User user, Book book)
        {
            if (user.IssuedBooks.Contains(book))
            {
                book.MarkIssued(); 
                Console.WriteLine($"Book '{book.Title}' reissued to {user.Name}.");
            }
            else
            {
                Console.WriteLine($"{user.Name} has not issued '{book.Title}' so cannot reissue.");
            }
        }

        public void CalculateFine(User user)
        {
            user.CalculateFine();
            Console.WriteLine($"Fines calculated for {user.Name} is {user.Fine}.");
        }

        public void AddBook(Book book)
        {
            books.Add(book);
        }

        public void RemoveBook(string isbn)
        {
            books.RemoveAll(b => b.ISBN == isbn);
        }

        public User Login(string name, int accountNumber)
        {
            return users.FirstOrDefault(u => u.Name == name && u.AccountNumber == accountNumber);
        }

        public void RegisterUser(string name, int accountNumber, string userType)
        {
            User newUser = null;

            if (userType.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                newUser = new Student { Name = name, AccountNumber = accountNumber };
            }
            else if (userType.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
            {
                newUser = new Teacher { Name = name, AccountNumber = accountNumber };
            }
            else if (userType.Equals("Staff", StringComparison.OrdinalIgnoreCase))
            {
                newUser = new LibraryStaff { Name = name, AccountNumber = accountNumber };
            }
            else
            {
                throw new ArgumentException("Invalid user type. Must be Student, Teacher, or Staff.");
            }

            users.Add(newUser);

            Console.WriteLine($"{userType} {name} registered successfully.");
        }

        public void ViewAllUsers()
        {
            foreach (var user in users)
            {
                Console.WriteLine($"User: {user.Name}, Account: {user.AccountNumber}");
            }
        }

        public void RemoveFine(User user)
        {
            user.ClearFine();
        }
    }
}
