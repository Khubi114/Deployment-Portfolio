using System;

namespace UnitConverterApp
{
    /// <summary>
    /// Converter — pure static conversion logic.
    /// All conversion methods are stateless and unit-tested friendly.
    /// </summary>
    public static class Converter
    {
        // ── Temperature ─────────────────────────────────────────────────

        /// <summary>Converts Celsius to Fahrenheit. Formula: (C × 9/5) + 32</summary>
        public static double CelsiusToFahrenheit(double celsius)
            => (celsius * 9.0 / 5.0) + 32.0;

        /// <summary>Converts Fahrenheit to Celsius. Formula: (F − 32) × 5/9</summary>
        public static double FahrenheitToCelsius(double fahrenheit)
            => (fahrenheit - 32.0) * 5.0 / 9.0;

        /// <summary>Converts Celsius to Kelvin. Formula: C + 273.15</summary>
        public static double CelsiusToKelvin(double celsius)
            => celsius + 273.15;

        /// <summary>Converts Kelvin to Celsius. Formula: K − 273.15</summary>
        public static double KelvinToCelsius(double kelvin)
            => kelvin - 273.15;

        // ── Distance ────────────────────────────────────────────────────

        /// <summary>Converts kilometres to miles. 1 km = 0.621371 miles</summary>
        public static double KilometresToMiles(double km)
            => km * 0.621371;

        /// <summary>Converts miles to kilometres. 1 mile = 1.60934 km</summary>
        public static double MilesToKilometres(double miles)
            => miles * 1.60934;

        // ── Weight ──────────────────────────────────────────────────────

        /// <summary>Converts kilograms to pounds. 1 kg = 2.20462 lb</summary>
        public static double KilogramsToPounds(double kg)
            => kg * 2.20462;

        /// <summary>Converts pounds to kilograms. 1 lb = 0.453592 kg</summary>
        public static double PoundsToKilograms(double pounds)
            => pounds * 0.453592;
    }

    /// <summary>
    /// ConsoleHelper — reusable console I/O utilities.
    /// Centralises formatting so Program.cs stays clean.
    /// </summary>
    public static class ConsoleHelper
    {
        /// <summary>Prints a section header in yellow.</summary>
        public static void PrintHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"── {title} ──────────────────────────────");
            Console.ResetColor();
            Console.WriteLine();
        }

        /// <summary>Prints a labelled result line in green.</summary>
        public static void PrintResult(string label, string value)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"  {label,-14}: ");
            Console.ResetColor();
            Console.WriteLine(value);
        }

        /// <summary>Prints an error message in red.</summary>
        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  ERROR: {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Prompts the user and reads a valid double.
        /// Loops until valid numeric input is received.
        /// </summary>
        public static double ReadDouble(string prompt)
        {
            double result;
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, out result))
                    return result;
                PrintError("Please enter a valid number.");
            }
        }
    }
}
