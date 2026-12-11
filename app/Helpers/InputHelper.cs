using System.Globalization;
using System.Text.RegularExpressions;

namespace WebshopApp.Helpers
{
    public static class  InputHelper
    {
        public const string NAME_REGEX_PATTERN = @"^[a-zA-ZčćžšđČĆŽŠĐ\s\-]{2,50}$";
        public const string PRODUCT_NAME_REGEX_PATTERN = @"^[a-zA-Z0-9čćžšđČĆŽŠĐ\s\-\.\""\+]{2,60}$";
        public const string EMAIL_REGEX_PATTERN = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        public static bool IsValidEmail(string email) => !string.IsNullOrWhiteSpace(email) && Regex.IsMatch(email.Trim(), EMAIL_REGEX_PATTERN);

        public static string? ReadValidateText(string prompt, string regexPattern, string errorMessage)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input) && Regex.IsMatch(input, regexPattern))
                {
                    return input;
                }
                Console.WriteLine($"Error: {errorMessage}");
                if(!AskToRetry())
                {
                    return null;
                }
            }
        }
        public static string? ReadNonEmptyText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }
                Console.WriteLine("Error: Input cannot be empty.");
                if (!AskToRetry())
                {
                    return null;
                }
            }
        }
        public static int? ReadPositiveInteger(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    return result;
                }
                Console.WriteLine("Error: Please enter a valid positive integer.");
                if (!AskToRetry())
                {
                    return null;
                }
            }
        }
        public static int? ReadIntRange(string prompt, int min, int max)
        {
            while (true)
            {
                int? value=ReadPositiveInteger(prompt);
                if(value == null)
                {
                    return null;
                }
                if (value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Error: Please enter a valid integer between {min} and {max}.");
                if (!AskToRetry())
                {
                    return null;
                }
            }
        }
        public static decimal? ReadPositiveDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine()?? string.Empty).Trim().Replace(',', '.');
                if (decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result) && result > 0)
                {
                    return Math.Round(result, 2);
                }
                Console.WriteLine("Error: Price must be a positive decimal number.");
                if (!AskToRetry())
                {
                    return null;
                }
            }
        }
        private static bool AskToRetry()
        {
            Console.Write("Do you want to try again? (y/n): ");
            string? response = Console.ReadLine()?.Trim().ToLower();
            return response == "y" || response == "yes";
        }
        public static void WaitForKeyPress()
        {
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
        }
    }
}