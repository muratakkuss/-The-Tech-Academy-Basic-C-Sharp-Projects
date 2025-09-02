using System;

namespace PackageDeliveryApp
{
    class ShippingCalculator
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

            Console.Write("Enter package weight: ");
            if (!float.TryParse(Console.ReadLine(), out float packageWeight))
            {
                Console.WriteLine("Input error. Weight must be a number.");
                return;
            }

            if (packageWeight > 50)
            {
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                return;
            }

            Console.Write("Enter package width: ");
            if (!float.TryParse(Console.ReadLine(), out float width))
            {
                Console.WriteLine("Invalid width.");
                return;
            }

            Console.Write("Enter package height: ");
            if (!float.TryParse(Console.ReadLine(), out float height))
            {
                Console.WriteLine("Invalid height.");
                return;
            }

            Console.Write("Enter package length: ");
            if (!float.TryParse(Console.ReadLine(), out float length))
            {
                Console.WriteLine("Invalid length.");
                return;
            }

            float dimensionSum = width + height + length;

            if (dimensionSum > 50)
            {
                Console.WriteLine("Package too big to be shipped via Package Express.");
                return;
            }

            float volume = width * height * length;
            float costEstimate = (volume * packageWeight) / 100;

            Console.WriteLine($"Your estimated total for shipping this package is: ${costEstimate:0.00}");
            Console.WriteLine("Thank you!");
        }
    }
}
