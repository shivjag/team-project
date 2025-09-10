using System;

// This is the main class for our density calculation application.
class Program
{
    // The Main method is the entry point of the C# application.
    static void Main(string[] args)
    {
        Console.WriteLine("--- Density Calculator ---");

        // 1. Get Mass from the user
        double mass = GetValidInput("Enter the mass of the object (e.g., in grams): ");

        // 2. Get Volume from the user
        double volume = GetValidInput("Enter the volume of the object (e.g., in cm^3): ", true);

        // 3. Calculate density
        // Density = Mass / Volume
        double density = mass / volume;

        // 4. Display the result
        // The ":F2" format specifier rounds the output to two decimal places.
        Console.WriteLine($"\nThe calculated density is: {density:F2} g/cm^3 (assuming grams and cubic centimeters).");
    }

    /// <summary>
    /// Prompts the user for a numeric value and validates the input.
    /// </summary>
    /// <param name="prompt">The message to display to the user.</param>
    /// <param name="checkForZero">If true, the function will not accept 0 as valid input.</param>
    /// <returns>A valid double value entered by the user.</returns>
    static double GetValidInput(string prompt, bool checkForZero = false)
    {
        double value;
        while (true) // Loop indefinitely until valid input is received
        {
            Console.Write(prompt);
            string? userInput = Console.ReadLine();

            // Try to convert the user's string input to a double.
            if (double.TryParse(userInput, out value))
            {
                // Input is a valid number.

                // Check if the value is positive.
                if (value <= 0)
                {
                    // If the value is zero or negative, show an error.
                    Console.WriteLine("Error: Please enter a positive number greater than zero.");
                    continue; // Ask for input again.
                }

                return value; // Return the valid, positive number.
            }
            else
            {
                // If TryParse fails, the input was not a valid number.
                Console.WriteLine("Error: Invalid input. Please enter a valid number.");
            }
        }
    }
}
