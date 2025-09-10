using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Maximum Heart Rate Calculator");
        Console.Write("Enter your age: ");

        // Read input
        string input = Console.ReadLine();

        // Convert input to integer
        if (int.TryParse(input, out int age) && age > 0)
        {
            int maxHeartRate = 220 - age;
            Console.WriteLine($"Your maximum heart rate is: {maxHeartRate} beats per minute (bpm).");
        }
        else
        {
            Console.WriteLine("Invalid age. Please enter a valid positive number.");
        }
    }
}

