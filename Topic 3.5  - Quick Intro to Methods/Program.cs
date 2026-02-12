// Name: Your Name Here

using System;

namespace CombinedMethodsProgram
{
    class Program
    {
        //Naika


        // ======================================================
        // MAIN METHOD
        // This is where the program starts running.
        // We call (use) our other methods from here.
        // ======================================================
        static void Main(string[] args)
        {
            // ================================
            // PART 1: Drawing Shapes
            // ================================
            Console.WriteLine("===== PART 1: Drawing Checkmarks =====");

            // Calling DrawCheck() four times
            DrawCheck();
            DrawCheck();
            DrawCheck();
            DrawCheck();

            Console.WriteLine("\n===== Drawing X Shapes =====");

            // Calling DrawX() twice
            DrawX();
            DrawX();



            // ================================
            // PART 2: Math Methods
            // ================================
            Console.WriteLine("\n===== PART 2: Square Method =====");

            double originalNumber = 6.0;

            // Call Square() and store the returned value
            double squaredResult = Square(originalNumber);

            Console.WriteLine("The square of " + originalNumber + " is " + squaredResult);



            Console.WriteLine("\n===== Final Price Method =====");

            double itemPrice = 50.00;

            // Call FinalPrice() and store returned value
            double finalPriceWithTax = FinalPrice(itemPrice);

            Console.WriteLine("Original price: $" + itemPrice);
            Console.WriteLine("Final price with 13% tax: $"
                              + Math.Round(finalPriceWithTax, 2));
            // Math.Round rounds to 2 decimal places



            Console.WriteLine("\n===== Circle Circumference Method =====");

            double circleRadius = 4.0;

            // Call CircleCircumference() and store result
            double circumferenceResult = CircleCircumference(circleRadius);

            Console.WriteLine("The circumference of a circle with radius "
                              + circleRadius + " is "
                              + Math.Round(circumferenceResult, 2));
        }



        // ======================================================
        // DRAWING METHODS (void = no return value)
        // ======================================================

        // This method draws a checkmark.
        // void means it does NOT return anything.
        public static void DrawCheck()
        {
            Console.WriteLine("  /");
            Console.WriteLine(" /");
            Console.WriteLine("\\  /");   // \\ prints one backslash
            Console.WriteLine(" \\/");
            Console.WriteLine();
        }


        // This method draws an X.
        public static void DrawX()
        {
            Console.WriteLine("\\   /");   // \\ prints \
            Console.WriteLine(" \\ /");
            Console.WriteLine("  X");
            Console.WriteLine(" / \\");
            Console.WriteLine("/   \\");
            Console.WriteLine();
        }



        // ======================================================
        // CALCULATION METHODS (double = returns a value)
        // ======================================================

        // Square method
        // Accepts a number
        // Returns number × number
        public static double Square(double number)
        {
            return number * number;
        }


        // FinalPrice method
        // Accepts a price
        // Returns price + 13% tax
        public static double FinalPrice(double price)
        {
            const double taxRate = 0.13;  // constant tax rate
            return price + (price * taxRate);
        }


        // CircleCircumference method
        // Accepts radius
        // Returns circumference using formula:
        // C = 2πr
        public static double CircleCircumference(double radius)
        {
            const double PiValue = 3.14159;
            return 2 * PiValue * radius;
        }
    }
}
