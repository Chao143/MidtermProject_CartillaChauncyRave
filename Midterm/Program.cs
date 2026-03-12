using System;
using System.Collections.Generic;
using System.IO;

class Subject
{
    public string SubjectID;
    public string SubjectName;
    public double Grade; 
}

class Student
{
    public string StudentID;
    public string FirstName;
    public string MiddleInitial;
    public string LastName;
    public string Birthdate;
    public int Age;
    public string Address;
    public string Contact;
    public string Course;
    public int Year;
    public List<Subject> Subjects = new List<Subject>();
}

class Program
{
    static List<Student> students = new List<Student>();
    static string file = "students.txt";

    static void Main()
    {

        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔════════════════════════════╗");
            Console.WriteLine("║         Main Menu          ║");
            Console.WriteLine("║ 1. Register Student        ║");
            Console.WriteLine("║ 2. Enroll Student Subjects ║");
            Console.WriteLine("║ 3. Enter Grades            ║");
            Console.WriteLine("║ 4. Show Grade by Student   ║");
            Console.WriteLine("║ 5. Exit                    ║");
            Console.WriteLine("╚════════════════════════════╝");
            Console.Write("Enter Choice: ");

            string input = Console.ReadLine();
            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 1:
                    RegisterStudent();
                    break;
                case 2:
                    EnrollSubjects();
                    break;
                case 3:
                    EnterGrades();
                    break;
                case 4:
                    ShowGrades();
                    break;
                case 5:
                    
                    Console.WriteLine("Saving data and exiting...");
                    return;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

    
    static int FindStudentIndex(string id)
    {
        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].FirstName == id || students[i].LastName == id || students[i].Contact == id)
                
                return i;
        }
        return -1;
    }


    static void RegisterStudent()
    {
        Console.WriteLine("\n--- REGISTER NEW STUDENT ---");
        Student s = new Student();

        Console.Write("Enter Student ID: ");
        s.StudentID = Console.ReadLine();

        foreach (var student in students)
        {
            if (student.StudentID == s.StudentID)
            {
                Console.WriteLine("Student ID already exists!");
                return;
            }
        }

        Console.Write("First Name: "); s.FirstName = Console.ReadLine();
        Console.Write("Middle Initial: "); s.MiddleInitial = Console.ReadLine();
        Console.Write("Last Name: "); s.LastName = Console.ReadLine();
        Console.Write("Birthdate (YYYY-MM-DD): "); s.Birthdate = Console.ReadLine();
        Console.Write("Address: "); s.Address = Console.ReadLine();
        Console.Write("Contact Number: "); s.Contact = Console.ReadLine();
        Console.Write("Course: "); s.Course = Console.ReadLine();

        int year;
        Console.Write("Year: ");
        while (!int.TryParse(Console.ReadLine()?.Trim(), out year))
        {
            Console.Write("Invalid year. Enter numeric year (e.g. 1): ");
        }
        s.Year = year;

        if (DateTime.TryParse(s.Birthdate, out var birth))
            s.Age = DateTime.Now.Year - birth.Year;
        else
            s.Age = 0;

        students.Add(s);
        Console.WriteLine("Student Registered Successfully!");
    }


    static void EnrollSubjects()
    {
        Console.WriteLine("\n--- ENROLL SUBJECTS ---");
        Console.Write("Enter Student ID (First Name): ");
        string id = Console.ReadLine();

        Student s = FindStudent(id);
        if (s == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        Console.WriteLine($"Enrolling for: {s.LastName}, {s.FirstName}");
        while (true)
        {
            Console.Write("Enter Subject Name (or 'done' to finish): ");
            string subName = Console.ReadLine();
            if (subName.ToLower() == "done") break;

            s.Subjects.Add(new Subject { SubjectName = subName, Grade = 0 });
        }
        
        Console.WriteLine("Enrollment updated.");
    }

    private static Student FindStudent(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        string lookup = id.Trim();
        for (int i = 0; i < students.Count; i++)
        {
            var s = students[i];
            if (string.Equals(s.FirstName, lookup, StringComparison.OrdinalIgnoreCase)
                || string.Equals(s.LastName, lookup, StringComparison.OrdinalIgnoreCase)
                || string.Equals(s.Contact, lookup, StringComparison.OrdinalIgnoreCase))
            {
                return s;
            }
        }

        return null;
    }

    
    static void EnterGrades()
    {
        Console.WriteLine("\n--- ENTER GRADES ---");
        Console.Write("Enter Student ID (First Name): ");
        string id = Console.ReadLine();

        Student s = FindStudent(id);
        if (s == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        Console.WriteLine("Available Subjects:");
        for (int i = 0; i < s.Subjects.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {s.Subjects[i].SubjectName} (Grade: {s.Subjects[i].Grade})");
        }

        Console.Write("Select Subject Number: ");
        int choice = int.Parse(Console.ReadLine());

        if (choice > 0 && choice <= s.Subjects.Count)
        {
            Console.Write("Enter Grade: ");
            s.Subjects[choice - 1].Grade = double.Parse(Console.ReadLine());
            
            Console.WriteLine("Grade updated.");
        }
        else
        {
            Console.WriteLine("Invalid selection.");
        }
    }

    
    static void ShowGrades()
    {
        Console.WriteLine("\n--- SHOW GRADES ---");
        Console.Write("Enter Student ID (First Name): ");
        string id = Console.ReadLine();

        Student s = FindStudent(id);
        if (s == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        Console.WriteLine($"\n{s.LastName}, {s.FirstName}");
        Console.WriteLine($"Course – {s.Course} – {s.Year}");
        Console.WriteLine("----------------------------------------");

        if (s.Subjects.Count == 0)
        {
            Console.WriteLine("No subjects enrolled.");
        }
        else
        {
            foreach (var sub in s.Subjects)
            {
                Console.WriteLine($"{sub.SubjectName} ______ {sub.Grade}");
            }
        }
        Console.WriteLine("----------------------------------------");
    }
}





