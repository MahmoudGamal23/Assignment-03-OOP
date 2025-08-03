
using System;
using System.Globalization;

namespace Assignment03
{
    [Flags]
    public enum SecurityLevel
    {
        Guest = 1,
        Developer = 2,
        Secretary = 4,
        DBA = 8,
        SecurityOfficer = Guest | Developer | Secretary | DBA
    }

    public enum Gender
    {
        M,
        F
    }

    public class HireDate : IComparable<HireDate>
    {
        public int Day { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public HireDate(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }

        public int CompareTo(HireDate other)
        {
            if (Year != other.Year) return Year.CompareTo(other.Year);
            if (Month != other.Month) return Month.CompareTo(other.Month);
            return Day.CompareTo(other.Day);
        }

        public override string ToString() => $"{Day:D2}/{Month:D2}/{Year}";
    }

    public class Employee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public SecurityLevel Security { get; set; }
        public double Salary { get; set; }
        public HireDate HireDate { get; set; }
        public Gender Gender { get; set; }

        public Employee(int id, string name, SecurityLevel security, double salary, HireDate hireDate, Gender gender)
        {
            ID = id;
            Name = name;
            Security = security;
            Salary = salary;
            HireDate = hireDate;
            Gender = gender;
        }

        public override string ToString()
        {
            return $"ID: {ID}, Name: {Name}, Gender: {Gender}, Security: {Security}, Hire Date: {HireDate}, Salary: {Salary.ToString("C", CultureInfo.CurrentCulture)}";
        }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }

        public Book(string title, string author, string isbn)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Author: {Author}, ISBN: {ISBN}");
        }
    }

    public class EBook : Book
    {
        public double FileSize { get; set; }

        public EBook(string title, string author, string isbn, double fileSize)
            : base(title, author, isbn)
        {
            FileSize = fileSize;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"File Size: {FileSize} MB");
        }
    }

    public class PrintedBook : Book
    {
        public int PageCount { get; set; }

        public PrintedBook(string title, string author, string isbn, int pageCount)
            : base(title, author, isbn)
        {
            PageCount = pageCount;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Pages: {PageCount}");
        }
    }

    class Program
    {
        static int boxingCounter = 0;

        static void Main()
        {
            Employee[] EmpArr = new Employee[3];
            EmpArr[0] = new Employee(1, "Ali", SecurityLevel.DBA, 10000, new HireDate(15, 3, 2020), Gender.M);
            EmpArr[1] = new Employee(2, "Mona", SecurityLevel.Guest, 5000, new HireDate(10, 5, 2022), Gender.F);
            EmpArr[2] = new Employee(3, "Sara", SecurityLevel.SecurityOfficer, 15000, new HireDate(1, 1, 2019), Gender.F);

            Array.Sort(EmpArr, (e1, e2) =>
            {
                object box1 = e1.HireDate;
                object box2 = e2.HireDate;
                boxingCounter += 2;
                HireDate h1 = (HireDate)box1;
                HireDate h2 = (HireDate)box2;
                return h1.CompareTo(h2);
            });

            Console.WriteLine("Sorted Employees by Hire Date:");
            foreach (var emp in EmpArr)
                Console.WriteLine(emp);

            Console.WriteLine($"\nBoxing/Unboxing Operations: {boxingCounter}");

            Console.WriteLine("\n--- Library System ---");
            Book ebook = new EBook("C# Basics", "Ahmed", "123456", 2.5);
            Book printed = new PrintedBook("OOP Concepts", "Salma", "789101", 350);
            ebook.DisplayInfo();
            printed.DisplayInfo();
        }
    }
}
