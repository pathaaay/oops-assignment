using System;
using System.Collections.Generic;

namespace LibraryManagement
{
    public enum MembershipType
    {
        Student,
        Regular,
        Admin,
    };

    public enum BookType
    {
        EBook,
        Physical,
    };

    public class Book
    {
        public string Title;
        public BookType Type;
        public bool isAvailable;

        public Book(string title, string type)
        {
            Title = title;
            Type = type;
            isAvailable = true;
        }
    }

    public class Member
    {
        public string Name;
        public MembershipType MembershipType;
        public List<Book> BorrowedBooks = new List<Book>();

        public Member(string name, string type)
        {
            Name = name;
            MembershipType = type;
        }

        public int GetBorrowLimit()
        {
            if (MembershipType.Student)
                return 3;
            else if (MembershipType.Regular)
                return 5;
            else
                return 1000;
        }

        public int GetBorrowDays()
        {
            if (MembershipType.Student)
                return 5;
            else if (MembershipType.Regular)
                return 30;
            else
                return 45;
        }
    }

    public class Transaction
    {
        public string BookTitle;
        public string MemberName;
        public DateTime BorrowDate;
        public DateTime DueDate;
        public DateTime ReturnDate;

        public Transaction(string bookTitle, string memberName, int borrowDays)
        {
            BookTitle = bookTitle;
            MemberName = memberName;
            BorrowDate = DateTime.Now;
            DueDate = BorrowDate.AddDays(borrowDays);
        }

        public int CalculateLateFee()
        {
            if (ReturnDate > DueDate)
            {
                int lateDays = (ReturnDate - DueDate).Days;
                return lateDays * 20;
            }
            return 0;
        }
    }

    class Program
    {
        static void Main()
        {
            Book book1 = new Book("C#", BookType.EBook);
            Book book2 = new Book("OOP", BookType.Physical);

            Member student = new Member("Aayush", MembershipType.Student);
            Member regular = new Member("Karan", MembershipType.Regular);

            if (book1.isAvailable && student.BorrowedBooks.Count < student.GetBorrowLimit())
            {
                book1.isAvailable = false;
                student.BorrowedBooks.Add(book1);
                Transaction tr = new Transaction(
                    book1.Title,
                    student.Name,
                    student.GetBorrowDays()
                );

                Console.WriteLine("Book successfully borrowed");
                Console.WriteLine("Due Date " + tr.DueDate);
                tr.ReturnDate = DateTime.Now.AddDays(20);
                int lateFee = tr.CalculateLateFee();
                Console.WriteLine("Late fee:" + lateFee);
            }
            else
            {
                Console.WriteLine("Cannot Borrow Book");
            }
        }
    }
}
