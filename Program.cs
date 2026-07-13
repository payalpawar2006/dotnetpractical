using System;
using System.Collections.Generic;

class Program
{
    static List<Student> students = new List<Student>();
    static List<Course> courses = new List<Course>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== STUDENT MANAGEMENT SYSTEM =====");
            Console.WriteLine("1. Student Management");
            Console.WriteLine("2. Course Management");
            Console.WriteLine("3. Register Course");
            Console.WriteLine("4. View Student Details");
            Console.WriteLine("5. Exit");

            Console.Write("Enter Choice: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    StudentMenu();
                    break;

                case 2:
                    CourseMenu();
                    break;

                case 3:
                    RegisterCourse();
                    break;

                case 4:
                    ViewStudent();
                    break;

                case 5:
                    return;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }

    static void StudentMenu()
    {
        Console.WriteLine("\n1. Register Student");
        Console.WriteLine("2. View Students");
        Console.WriteLine("3. Search Student");

        int ch = Convert.ToInt32(Console.ReadLine());

        switch (ch)
        {
            case 1:

                Student s = new Student();

                Console.Write("Student ID: ");
                s.StudentID = Convert.ToInt32(Console.ReadLine());

                Console.Write("Student Name: ");
                s.StudentName = Console.ReadLine();

                Console.Write("Department: ");
                s.Department = Console.ReadLine();

                Console.Write("Student Type (Regular/Scholarship/Part-Time): ");
                s.StudentType = Console.ReadLine();

                students.Add(s);

                Console.WriteLine("Student Registered Successfully");
                break;

            case 2:

                foreach (Student st in students)
                {
                    Console.WriteLine(st.StudentID + " " + st.StudentName + " " + st.Department);
                }

                break;

            case 3:

                Console.Write("Enter Student ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                Student student = students.Find(x => x.StudentID == id);

                if (student != null)
                    Console.WriteLine(student.StudentName);
                else
                    Console.WriteLine("Student Not Found");

                break;
        }
    }

    static void CourseMenu()
    {
        Console.WriteLine("\n1. Add Course");
        Console.WriteLine("2. View Courses");

        int ch = Convert.ToInt32(Console.ReadLine());

        switch (ch)
        {
            case 1:

                Course c = new Course();

                Console.Write("Course ID: ");
                c.CourseID = Convert.ToInt32(Console.ReadLine());

                Console.Write("Course Name: ");
                c.CourseName = Console.ReadLine();

                Console.Write("Credits: ");
                c.Credits = Convert.ToInt32(Console.ReadLine());

                courses.Add(c);

                Console.WriteLine("Course Added");
                break;

            case 2:

                foreach (Course co in courses)
                {
                    Console.WriteLine(co.CourseID + " " + co.CourseName + " Credits:" + co.Credits);
                }

                break;
        }
    }

    static void RegisterCourse()
    {
        Console.Write("Student ID: ");
        int sid = Convert.ToInt32(Console.ReadLine());

        Student student = students.Find(x => x.StudentID == sid);

        if (student == null)
        {
            Console.WriteLine("Student Not Found");
            return;
        }

        if (student.EnrolledCourses.Count >= 5)
        {
            Console.WriteLine("Maximum 5 Courses Allowed");
            return;
        }

        Console.Write("Course ID: ");
        int cid = Convert.ToInt32(Console.ReadLine());

        Course course = courses.Find(x => x.CourseID == cid);

        if (course == null)
        {
            Console.WriteLine("Course Not Found");
            return;
        }

        if (student.EnrolledCourses.Exists(x => x.CourseID == cid))
        {
            Console.WriteLine("Course Already Registered");
            return;
        }

        student.EnrolledCourses.Add(course);

        Console.WriteLine("Course Registered Successfully");
    }

    static void ViewStudent()
    {
        Console.Write("Student ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Student student = students.Find(x => x.StudentID == id);

        if (student == null)
        {
            Console.WriteLine("Student Not Found");
            return;
        }

        Console.WriteLine("\nStudent ID : " + student.StudentID);
        Console.WriteLine("Name       : " + student.StudentName);
        Console.WriteLine("Department : " + student.Department);
        Console.WriteLine("Type       : " + student.StudentType);

        Console.WriteLine("\nCourses:");

        foreach (Course c in student.EnrolledCourses)
        {
            Console.WriteLine(c.CourseName + " (" + c.Credits + " Credits)");
        }

        Console.WriteLine("\nTotal Credits : " + student.TotalCredits());
        Console.WriteLine("Total Fee     : ₹" + student.CalculateFee());
    }
}