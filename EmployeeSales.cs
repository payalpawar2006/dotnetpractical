/*using System;

class EmployeeSales
{
    static void Main()
    {
        int[] sales = { 25000, 32000, 18000, 40000, 27000, 35000 };

        int total = 0;
        int highest = sales[0];
        int lowest = sales[0];

        Console.WriteLine("Monthly Sales of Employees:");

        foreach (int sale in sales)
        {
            Console.WriteLine("₹" + sale);
            total += sale;

            if (sale > highest)
                highest = sale;

            if (sale < lowest)
                lowest = sale;
        }

        double average = (double)total / sales.Length;

        Console.WriteLine("\nTotal Sales: ₹" + total);
        Console.WriteLine("Average Sales: ₹" + average);
        Console.WriteLine("Highest Sales: ₹" + highest);
        Console.WriteLine("Lowest Sales: ₹" + lowest);
    }
}*/