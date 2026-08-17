using System;

namespace UnitConverterApp
{
    /// <summary>
    /// UnitConverterApp — Custom Desktop Application
    /// Deployment Activity 1: Credit Task (Task 1.2)
    /// Student: Khubi Shah | ID: 105933114
    ///
    /// A console-based unit converter supporting:
    ///   - Temperature  (Celsius ↔ Fahrenheit ↔ Kelvin)
    ///   - Distance     (km ↔ miles ↔ metres)
    ///   - Weight       (kg ↔ pounds ↔ grams)
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "UnitConverter v1.0 — Khubi Shah";
            DisplayBanner();

            bool running = true;
            while (running)
            {
                DisplayMenu();
                string choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        RunTemperatureConverter();
                        break;
                    case "2":
                        RunDistanceConverter();
                        break;
                    case "3":
                        RunWeightConverter();
                        break;
                    case "4":
                        running = false;
                        Console.WriteLine("\nExiting UnitConverter. Goodbye!");
                        break;
                    default:
                        ConsoleHelper.PrintError("Invalid option. Please enter 1, 2, 3, or 4.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to return to the menu...");
                    Console.ReadKey();
                    Console.Clear();
                    DisplayBanner();
                }
            }
        }

        static void DisplayBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine("║         UNIT CONVERTER v1.0              ║");
            Console.WriteLine("║   Deployment Activity 1 — Credit Task    ║");
            Console.WriteLine("║   Student: Khubi Shah | ID: 105933114    ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        static void DisplayMenu()
        {
            Console.WriteLine("Select a conversion category:");
            Console.WriteLine("  [1] Temperature  (°C / °F / K)");
            Console.WriteLine("  [2] Distance      (km / miles / metres)");
            Console.WriteLine("  [3] Weight        (kg / pounds / grams)");
            Console.WriteLine("  [4] Exit");
            Console.Write("\nEnter choice: ");
        }

        // ─── Temperature ────────────────────────────────────────────────
        static void RunTemperatureConverter()
        {
            Console.Clear();
            ConsoleHelper.PrintHeader("TEMPERATURE CONVERTER");

            double value = ConsoleHelper.ReadDouble("Enter temperature value: ");

            Console.WriteLine("\nConvert FROM:");
            Console.WriteLine("  [1] Celsius  [2] Fahrenheit  [3] Kelvin");
            Console.Write("Choice: ");
            string from = Console.ReadLine()?.Trim();

            double celsius;
            string fromUnit;

            switch (from)
            {
                case "1": celsius = value;                              fromUnit = "°C"; break;
                case "2": celsius = Converter.FahrenheitToCelsius(value); fromUnit = "°F"; break;
                case "3": celsius = Converter.KelvinToCelsius(value);    fromUnit = "K";  break;
                default:
                    ConsoleHelper.PrintError("Invalid input.");
                    return;
            }

            Console.WriteLine($"\nResults for {value} {fromUnit}:");
            ConsoleHelper.PrintResult("Celsius",    $"{celsius:F4} °C");
            ConsoleHelper.PrintResult("Fahrenheit", $"{Converter.CelsiusToFahrenheit(celsius):F4} °F");
            ConsoleHelper.PrintResult("Kelvin",     $"{Converter.CelsiusToKelvin(celsius):F4} K");
        }

        // ─── Distance ───────────────────────────────────────────────────
        static void RunDistanceConverter()
        {
            Console.Clear();
            ConsoleHelper.PrintHeader("DISTANCE CONVERTER");

            double value = ConsoleHelper.ReadDouble("Enter distance value: ");

            Console.WriteLine("\nConvert FROM:");
            Console.WriteLine("  [1] Kilometres  [2] Miles  [3] Metres");
            Console.Write("Choice: ");
            string from = Console.ReadLine()?.Trim();

            double km;
            string fromUnit;

            switch (from)
            {
                case "1": km = value;                             fromUnit = "km";  break;
                case "2": km = Converter.MilesToKilometres(value); fromUnit = "mi";  break;
                case "3": km = value / 1000.0;                   fromUnit = "m";   break;
                default:
                    ConsoleHelper.PrintError("Invalid input.");
                    return;
            }

            Console.WriteLine($"\nResults for {value} {fromUnit}:");
            ConsoleHelper.PrintResult("Kilometres", $"{km:F4} km");
            ConsoleHelper.PrintResult("Miles",      $"{Converter.KilometresToMiles(km):F4} mi");
            ConsoleHelper.PrintResult("Metres",     $"{km * 1000:F4} m");
        }

        // ─── Weight ─────────────────────────────────────────────────────
        static void RunWeightConverter()
        {
            Console.Clear();
            ConsoleHelper.PrintHeader("WEIGHT CONVERTER");

            double value = ConsoleHelper.ReadDouble("Enter weight value: ");

            Console.WriteLine("\nConvert FROM:");
            Console.WriteLine("  [1] Kilograms  [2] Pounds  [3] Grams");
            Console.Write("Choice: ");
            string from = Console.ReadLine()?.Trim();

            double kg;
            string fromUnit;

            switch (from)
            {
                case "1": kg = value;                          fromUnit = "kg"; break;
                case "2": kg = Converter.PoundsToKilograms(value); fromUnit = "lb"; break;
                case "3": kg = value / 1000.0;                fromUnit = "g";  break;
                default:
                    ConsoleHelper.PrintError("Invalid input.");
                    return;
            }

            Console.WriteLine($"\nResults for {value} {fromUnit}:");
            ConsoleHelper.PrintResult("Kilograms", $"{kg:F4} kg");
            ConsoleHelper.PrintResult("Pounds",    $"{Converter.KilogramsToPounds(kg):F4} lb");
            ConsoleHelper.PrintResult("Grams",     $"{kg * 1000:F4} g");
        }
    }
}
