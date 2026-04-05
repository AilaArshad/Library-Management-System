using System;
using System.Collections.Generic;

namespace Library_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            library.AddBook(new Book { Title = "C# Basics", Author = "John Doe", ISBN = "1111", Category = "Programming" });
            library.AddBook(new Book { Title = "Java Fundamentals", Author = "Jane Smith", ISBN = "2222", Category = "Programming" });
            library.AddBook(new Book { Title = "Mathematics 101", Author = "Albert Einstein", ISBN = "3333", Category = "Math" });

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Library Management System ===");
                Console.WriteLine("1. Register User");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");
                Console.Write("Choose option: ");
                string mainChoice = Console.ReadLine();

                switch (mainChoice)
                {
                    case "1":
                        Console.Write("Enter Name: ");
                        string name = Console.ReadLine();
                        Console.Write("Enter Account Number: ");
                        int acc = int.Parse(Console.ReadLine());
                        Console.Write("Enter User Type (Student/Teacher/Staff): ");
                        string userType = Console.ReadLine();
                        try
                        {
                            library.RegisterUser(name, acc, userType);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case "2":
                        Console.Write("Enter Name: ");
                        string loginName = Console.ReadLine();
                        Console.Write("Enter Account Number: ");
                        int loginAcc = int.Parse(Console.ReadLine());

                        User loggedUser = library.Login(loginName, loginAcc);
                        if (loggedUser == null)
                        {
                            Console.WriteLine("Invalid credentials!");
                            break;
                        }

                        bool logout = false;
                        while (!logout)
                        {
                            Console.WriteLine($"\n--- Welcome {loggedUser.Name} ({loggedUser.GetType().Name}) ---");

                            if (loggedUser is LibraryStaff)
                            {
                                Console.WriteLine("1. Search Book by ISBN");
                                Console.WriteLine("2. Issue Book");
                                Console.WriteLine("3. Return Book");
                                Console.WriteLine("4. Reissue Book");
                                Console.WriteLine("5. Add Book");
                                Console.WriteLine("6. Remove Book");
                                Console.WriteLine("7. View All Users");
                                Console.WriteLine("8. Remove Fine");
                                Console.WriteLine("0. Logout");
                            }
                            else
                            {
                                Console.WriteLine("1. Search Book by ISBN");
                                Console.WriteLine("2. Issue Book");
                                Console.WriteLine("3. Return Book");
                                Console.WriteLine("4. Reissue Book");
                                Console.WriteLine("0. Logout");
                            }

                            Console.Write("Choose option: ");
                            string choice = Console.ReadLine();

                            switch (choice)
                            {
                                case "1":
                                    Console.Write("Enter ISBN: ");
                                    string isbn = Console.ReadLine();
                                    Book foundByISBN = library.SearchItem(isbn);
                                    if (foundByISBN != null)
                                        Console.WriteLine($"Book Found: {foundByISBN.Title}, Status: {foundByISBN.Status}");
                                    else
                                        Console.WriteLine("Book not found!");
                                    break;

                                case "2":
                                    Console.Write("Enter ISBN of Book to Issue: ");
                                    string issueISBN = Console.ReadLine();
                                    Book issueBook = library.SearchItem(issueISBN);
                                    if (issueBook != null)
                                        library.IssueBook(loggedUser, issueBook);
                                    else
                                        Console.WriteLine("Book not found!");
                                    break;

                                case "3":
                                    Console.Write("Enter ISBN of Book to Return: ");
                                    string returnISBN = Console.ReadLine();
                                    Book returnBook = library.SearchItem(returnISBN);
                                    if (returnBook != null)
                                        library.ReturnBook(loggedUser, returnBook);
                                    else
                                        Console.WriteLine("Book not found!");
                                    break;

                                case "4":
                                    Console.Write("Enter ISBN of Book to Reissue: ");
                                    string reissueISBN = Console.ReadLine();
                                    Book reissueBook = library.SearchItem(reissueISBN);
                                    if (reissueBook != null)
                                        library.ReissueBook(loggedUser, reissueBook);
                                    else
                                        Console.WriteLine("Book not found!");
                                    break;

                                case "5":
                                    if (loggedUser is LibraryStaff)
                                    {
                                        Book newBook = new Book();
                                        Console.Write("Enter Title: "); newBook.Title = Console.ReadLine();
                                        Console.Write("Enter Author: "); newBook.Author = Console.ReadLine();
                                        Console.Write("Enter ISBN: "); newBook.ISBN = Console.ReadLine();
                                        Console.Write("Enter Category: "); newBook.Category = Console.ReadLine();
                                        library.AddBook(newBook);
                                        Console.WriteLine("Book added successfully!");
                                    }
                                    else
                                        Console.WriteLine("Invalid option!");
                                    break;

                                case "6":
                                    if (loggedUser is LibraryStaff)
                                    {
                                        Console.Write("Enter ISBN of Book to Remove: ");
                                        string removeISBN = Console.ReadLine();
                                        library.RemoveBook(removeISBN);
                                        Console.WriteLine("Book removed if existed.");
                                    }
                                    else
                                        Console.WriteLine("Invalid option!");
                                    break;

                                case "7":
                                    if (loggedUser is LibraryStaff)
                                        library.ViewAllUsers();
                                    else
                                        Console.WriteLine("Invalid option!");
                                    break;

                                case "8":
                                    if (loggedUser is LibraryStaff)
                                    {
                                        Console.Write("Enter User Account Number to Clear Fine: ");
                                        int fineAcc = int.Parse(Console.ReadLine());
                                        User u = library.Login("", fineAcc);
                                        if (u != null)
                                        {
                                            library.RemoveFine(u);
                                            Console.WriteLine("Fine cleared!");
                                        }
                                        else
                                            Console.WriteLine("User not found!");
                                    }
                                    else
                                        Console.WriteLine("Invalid option!");
                                    break;

                                case "0":
                                    logout = true;
                                    break;

                                default:
                                    Console.WriteLine("Invalid choice!");
                                    break;
                            }
                        }
                        break;

                    case "3":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }

            Console.WriteLine("Library system exited. Goodbye!");
        }
    }
}