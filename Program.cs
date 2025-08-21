using System;

namespace Exceptions_Heath_Karter
{
    internal class Program
    {
        // Method to divide two floats
        static float Divide(float a, float b)
        {
            // Throw exception if denominator is zero
            if (b == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero!");
            }
            // Otherwise return the division result
            return a / b;
        }

        // Method to check if someone is old enough to play mature games
        static void CheckAge(int age)
        {
            if (age >= 17)
            {
                Console.WriteLine($"You are {age}, you can play mature games!");
            }
            else
            {
                // Throw exception if too young
                throw new ArgumentException($"Age {age} is too young to play mature games.");
            }
        }

        static void Main(string[] args)
        {
            // Create and assign two float variables
            float num1 = 10f;   // numerator
            float num2 = 0f;    // denominator initialized to zero
            float result = 0f;  // store result of division

            // Generate random age between 2 and 30
            Random r = new Random();
            int age = r.Next(2, 31);

            try
            {
                // Attempt division with denominator = 0
                result = Divide(num1, num2);
                Console.WriteLine($"Result: {result}");
            }
            catch (DivideByZeroException ex)
            {
                // Print the error message
                Console.WriteLine("Error: " + ex.Message);
                Console.WriteLine("Please TRY to input a floating point number other than zero:");

                try
                {
                    // Get user input as denominator
                    float userInput = (float)Convert.ToDouble(Console.ReadLine());

                    // Try division again with user input
                    result = Divide(num1, userInput);

                    // Print result if successful
                    Console.WriteLine($"Result: {result}");
                }
                catch (Exception innerEx)
                {
                    // Catch any new errors from bad input (non-numbers, zero again, etc.)
                    Console.WriteLine("Error: " + innerEx.Message);
                }
            }
            finally
            {
                // Always runs no matter what
                Console.WriteLine($"Calculations completed, with result of {result}!");
            }

            // Check random age
            try
            {
                CheckAge(age);
            }
            catch (ArgumentException ex)
            {
                // Custom error message for too young ages
                Console.WriteLine(ex.Message);
            }
        }
    }
}
