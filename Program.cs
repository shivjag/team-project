// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a sentence:");
        string sentence = Console.ReadLine();

        int letterCount = 0;

        foreach (char c in sentence)
        {
            if (Char.IsLetter(c))
            {
                letterCount++;
            }
        }

        Console.WriteLine($"The number of letters in the sentence is: {letterCount}");
    }
}
