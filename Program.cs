using System.Text.Json;

List<Account> accounts = new List<Account>();

if (File.Exists("accounts.json"))
{
    string json = File.ReadAllText("accounts.json");
    accounts = JsonSerializer.Deserialize<List<Account>>(json) ?? new();
}
else
{
    // If the file doesn't exist, create it with an empty list of accounts
    File.WriteAllText("accounts.json", "[]");
}

// accounts.Add(new Account{ Name = "Micheal", Balance = 1000});
// accounts.Add(new Account{ Name = "Dylan", Balance = 5000});


// Login
Console.WriteLine("Welcome to the Bank Account Management System!");

Console.Write("Enter your account name: ");
string? accountName = Console.ReadLine();

Account? loggedInAccount = accounts.FirstOrDefault(a => a.Name == accountName);

if (loggedInAccount == null)
{
    // Console.WriteLine("Account not found.");
    // return;
    loggedInAccount = new Account { Name = accountName ?? "newUser_" + accounts.Count + 1, Balance = 0 };
    accounts.Add(loggedInAccount);
    Console.WriteLine($"New account created for {loggedInAccount.Name} with a balance of {loggedInAccount.Balance:C}");
}

Console.WriteLine("Welcome, " + loggedInAccount.Name + "!");

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n1. Check Balance\n2. Deposit\n3. Withdraw\n4. Transfer Funds\n5. View Transaction History \n6. View All Accounts\n7. Exit Menu");

    Console.Write("Please select an option: ");

    string? choice = Console.ReadLine();

    Console.WriteLine();


    switch (choice)
    {
        case "1":
            Console.WriteLine($"Your current balance is: {loggedInAccount.Balance:C}");
            loggedInAccount.History.Add($"Checked balance: {loggedInAccount.Balance:C}");
            break;


        case "2":
        {
            bool transactionCompleted = false;

            while (!transactionCompleted)
            {
                Console.Write("Enter the amount to deposit: ");

                if (TryGetPositiveAmount(out decimal depositAmount))
                {
                    loggedInAccount.Balance += depositAmount;
                    Console.WriteLine($"Deposited {depositAmount:C}. New balance is: {loggedInAccount.Balance:C}");
                    loggedInAccount.History.Add($"Deposited {depositAmount:C}");

                    transactionCompleted = true;
                }
                else
                {
                    Console.WriteLine("Invalid deposit amount. Please enter a valid positive number.");

                    transactionCompleted = !AskToRetry();
                }
            }

            break;
        }

        case "3":
        {
            bool transactionCompleted = false;

            while (!transactionCompleted)
            {
                Console.Write("Enter the amount to withdraw: ");

                if (TryGetPositiveAmount(out decimal withdrawAmount))
                {
                    if (withdrawAmount <= loggedInAccount.Balance)
                    {
                        loggedInAccount.Balance -= withdrawAmount;
                        Console.WriteLine($"Withdrew {withdrawAmount:C}. New balance is: {loggedInAccount.Balance:C}");
                        loggedInAccount.History.Add($"Withdrew {withdrawAmount:C}");
                        transactionCompleted = true;
                    }
                    else
                    {
                        Console.WriteLine("Insufficient funds for this withdrawal.");

                        transactionCompleted = !AskToRetry();
                    }
                }
                else
                {
                    Console.WriteLine("Invalid withdrawal amount. Please enter a valid positive number.");

                    transactionCompleted = !AskToRetry();
                }
            }

            break;
        }


        case "4":
        {
            bool transferCompleted = false;

            while (!transferCompleted)
            {
                Console.WriteLine("Transfer Funds");
                Console.Write("Enter the recipient's account name: ");

                string recipientName = Console.ReadLine()?.Trim() ?? "";

                Account? recipient = accounts.FirstOrDefault(
                    a => a.Name.Equals(recipientName, StringComparison.OrdinalIgnoreCase)
                );

                // Check whether the recipient exists
                if (recipient == null)
                {
                    Console.WriteLine("Recipient account not found.");

                    if (!AskToRetry())
                        break;

                    continue;
                }

                // Prevent transferring to your own account
                if (recipient == loggedInAccount)
                {
                    Console.WriteLine("You cannot transfer funds to your own account.");

                    if (!AskToRetry())
                        break;

                    continue;
                }

                // Validate the transfer amount
                Console.Write("Enter the amount to transfer: ");

                if (!TryGetPositiveAmount(out decimal transferAmount))
                {
                    Console.WriteLine("Invalid transfer amount. Please enter a valid positive number.");

                    if (!AskToRetry())
                        break;

                    continue;
                }

                // Check available balance
                if (transferAmount > loggedInAccount.Balance)
                {
                    Console.WriteLine("Insufficient funds for this transfer.");

                    if (!AskToRetry())
                        break;

                    continue;
                }

                // Process the transfer
                loggedInAccount.Balance -= transferAmount;
                recipient.Balance += transferAmount;

                Console.WriteLine(
                    $"Successfully transferred {transferAmount:C} to {recipient.Name}."
                );

                Console.WriteLine(
                    $"Your new balance is: {loggedInAccount.Balance:C}"
                );

                loggedInAccount.History.Add($"Transferred {transferAmount:C} to {recipient.Name}");
                recipient.History.Add($"Received {transferAmount:C} from {loggedInAccount.Name}");

                transferCompleted = true;
            }

            break;
        }

        case "5":
            Console.WriteLine($"{loggedInAccount.Name}'s Transaction History:");
            if (loggedInAccount.History.Count == 0)
            {
                Console.WriteLine("No transactions found.");
            }
            else
            {
                foreach (string transaction in loggedInAccount.History)
                {
                    Console.WriteLine($" - {transaction}");
                }
            }
            break;

        case "6":
            Console.WriteLine("All Accounts:");
            foreach (var account in accounts)
            {
                Console.WriteLine($" - {account.Name}: {account.Balance:C}");
            }
            loggedInAccount.History.Add("Viewed all accounts");
            break;

        case "7":

            // Save the accounts to the JSON file before exiting
            File.WriteAllText("accounts.json", JsonSerializer.Serialize(accounts, new JsonSerializerOptions { WriteIndented = true }));

            isRunning = false;
            Console.WriteLine("Exiting the menu. Thank you!");
            break;

        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }

}

static bool IsValidNumber(string input, out decimal number)
{
    return decimal.TryParse(input, out number);
}

static bool IsPositiveNumber(decimal number)
{
    return number > 0;
}

static bool TryGetPositiveAmount(out decimal amount)
{
    string input = Console.ReadLine() ?? "";

    return IsValidNumber(input, out amount) && IsPositiveNumber(amount);
}

static bool AskToRetry()
{
    while (true)
    {
        Console.Write("\nWould you like to try again? (Y/N): ");

        string response = Console.ReadLine()?.Trim().ToUpper() ?? "";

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

class Account
{
    public required string Name { get; set; }
    public decimal Balance { get; set; }

    public List<string> History { get; set; } = new();
}