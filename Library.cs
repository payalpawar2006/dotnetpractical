using System;
using System.Collections.Generic;

class Library
{
    static void Main()
    {
        List<string> books = new List<string>()
        {
            "Java",
            "Python",
            "C#",
            "Data Structures",
            "Operating System"
        };

        Console.WriteLine("Available Books:");

        foreach (string book in books)
        {
            Console.WriteLine(book);
        }

        // Add a new book
        books.Add("Computer Networks");

        // Remove an old book
        books.Remove("Python");

        Console.WriteLine("\nUpdated Book List:");

        foreach (string book in books)
        {
            Console.WriteLine(book);
        }

        Console.WriteLine("\nTotal Books: " + books.Count);
    }
}