using System.Collections.Generic;

class Student
{
    public int StudentID { get; set; }
    public string StudentName { get; set; }
    public string Department { get; set; }
    public string StudentType { get; set; }

    public List<Course> EnrolledCourses = new List<Course>();

    public int TotalCredits()
    {
        int total = 0;

        foreach (Course c in EnrolledCourses)
        {
            total += c.Credits;
        }

        return total;
    }

    public double CalculateFee()
    {
        int credits = TotalCredits();

        if (StudentType.ToLower() == "regular")
        {
            return credits * 1000;
        }
        else if (StudentType.ToLower() == "scholarship")
        {
            return credits * 500;
        }
        else if (StudentType.ToLower() == "part-time")
        {
            return credits * 800;
        }

        return 0;
    }
}