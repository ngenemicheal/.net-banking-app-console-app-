namespace banking_application.Helpers;

// These helpers keep repeated input-validation logic out of the menu code.
public static class InputHelper
{
    public static bool IsValidNumber(string input, out decimal number)
    {
        return decimal.TryParse(input, out number);
    }

    public static bool IsPositiveNumber(decimal number)
    {
        return number > 0;
    }

    public static bool TryGetPositiveAmount(out decimal amount)
    {
        string input = Console.ReadLine() ?? string.Empty;
        return IsValidNumber(input, out amount) && IsPositiveNumber(amount);
    }

    public static bool AskToRetry()
    {
        while (true)
        {
            Console.Write("\nWould you like to try again? (Y/N): ");

            string response = Console.ReadLine()?.Trim().ToUpper() ?? string.Empty;

            if (response == "Y")
            {
                return true;
            }

            if (response == "N")
            {
                return false;
            }

            Console.WriteLine("Invalid choice. Please enter Y or N.");
        }
    }
}
