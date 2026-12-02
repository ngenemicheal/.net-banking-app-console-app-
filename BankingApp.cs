using banking_application.Helpers;
using banking_application.Models;
using banking_application.Services;

namespace banking_application;

// This class contains the menu-driven console workflow for the whole app.
public class BankingApp
{
    private readonly AccountStorage _storage;
    private readonly List<Account> _accounts;

    public BankingApp(AccountStorage storage)
    {
        _storage = storage;
        _accounts = _storage.LoadAccounts();
    }

    public void Run()
    {
        Account loggedInAccount = Login();

        Console.WriteLine($"Welcome, {loggedInAccount.Name}!");

        bool isRunning = true;

        while (isRunning)
        {
            DisplayMenu();

            Console.Write("Please select an option: ");
            string? choice = Console.ReadLine();

            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CheckBalance(loggedInAccount);
                    break;
                case "2":
                    Deposit(loggedInAccount);
                    break;
                case "3":
                    Withdraw(loggedInAccount);
                    break;
                case "4":
                    TransferFunds(loggedInAccount);
                    break;
                case "5":
                    ViewTransactionHistory(loggedInAccount);
                    break;
                case "6":
                    ViewAllAccounts(loggedInAccount);
                    break;
                case "7":
                    _storage.SaveAccounts(_accounts);
                    Console.WriteLine("Exiting the menu. Thank you!");
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    private Account Login()
    {
        Console.WriteLine("Welcome to the Bank Account Management System!");
        Console.Write("Enter your account name: ");

        string? accountName = Console.ReadLine();

        Account? existingAccount = _accounts.FirstOrDefault(
            account => account.Name == accountName
        );

        if (existingAccount != null)
        {
            return existingAccount;
        }

        Account newAccount = new()
        {
            Name = accountName ?? $"newUser_{_accounts.Count + 1}",
            Balance = 0
        };

        _accounts.Add(newAccount);
        Console.WriteLine(
            $"New account created for {newAccount.Name} with a balance of {newAccount.Balance:C}"
        );

        return newAccount;
    }

    private static void DisplayMenu()
    {
        Console.WriteLine(
            "\n1. Check Balance\n2. Deposit\n3. Withdraw\n4. Transfer Funds\n5. View Transaction History \n6. View All Accounts\n7. Exit Menu"
        );
    }

    private static void CheckBalance(Account account)
    {
        Console.WriteLine($"Your current balance is: {account.Balance:C}");
        account.History.Add($"Checked balance: {account.Balance:C}");
    }

    private static void Deposit(Account account)
    {
        bool transactionCompleted = false;

        while (!transactionCompleted)
        {
            Console.Write("Enter the amount to deposit: ");

            if (InputHelper.TryGetPositiveAmount(out decimal depositAmount))
            {
                account.Balance += depositAmount;
                Console.WriteLine(
                    $"Deposited {depositAmount:C}. New balance is: {account.Balance:C}"
                );
                account.History.Add($"Deposited {depositAmount:C}");
                transactionCompleted = true;
            }
            else
            {
                Console.WriteLine("Invalid deposit amount. Please enter a valid positive number.");
                transactionCompleted = !InputHelper.AskToRetry();
            }
        }
    }

    private static void Withdraw(Account account)
    {
        bool transactionCompleted = false;

        while (!transactionCompleted)
        {
            Console.Write("Enter the amount to withdraw: ");

            if (InputHelper.TryGetPositiveAmount(out decimal withdrawAmount))
            {
                if (withdrawAmount <= account.Balance)
                {
                    account.Balance -= withdrawAmount;
                    Console.WriteLine(
                        $"Withdrew {withdrawAmount:C}. New balance is: {account.Balance:C}"
                    );
                    account.History.Add($"Withdrew {withdrawAmount:C}");
                    transactionCompleted = true;
                }
                else
                {
                    Console.WriteLine("Insufficient funds for this withdrawal.");
                    transactionCompleted = !InputHelper.AskToRetry();
                }
            }
            else
            {
                Console.WriteLine("Invalid withdrawal amount. Please enter a valid positive number.");
                transactionCompleted = !InputHelper.AskToRetry();
            }
        }
    }

    private void TransferFunds(Account loggedInAccount)
    {
        bool transferCompleted = false;

        while (!transferCompleted)
        {
            Console.WriteLine("Transfer Funds");
            Console.Write("Enter the recipient's account name: ");

            string recipientName = Console.ReadLine()?.Trim() ?? string.Empty;

            Account? recipient = _accounts.FirstOrDefault(
                account => account.Name.Equals(recipientName, StringComparison.OrdinalIgnoreCase)
            );

            if (recipient == null)
            {
                Console.WriteLine("Recipient account not found.");

                if (!InputHelper.AskToRetry())
                {
                    break;
                }

                continue;
            }

            if (recipient == loggedInAccount)
            {
                Console.WriteLine("You cannot transfer funds to your own account.");

                if (!InputHelper.AskToRetry())
                {
                    break;
                }

                continue;
            }

            Console.Write("Enter the amount to transfer: ");

            if (!InputHelper.TryGetPositiveAmount(out decimal transferAmount))
            {
                Console.WriteLine("Invalid transfer amount. Please enter a valid positive number.");

                if (!InputHelper.AskToRetry())
                {
                    break;
                }

                continue;
            }

            if (transferAmount > loggedInAccount.Balance)
            {
                Console.WriteLine("Insufficient funds for this transfer.");

                if (!InputHelper.AskToRetry())
                {
                    break;
                }

                continue;
            }

            loggedInAccount.Balance -= transferAmount;
            recipient.Balance += transferAmount;

            Console.WriteLine($"Successfully transferred {transferAmount:C} to {recipient.Name}.");
            Console.WriteLine($"Your new balance is: {loggedInAccount.Balance:C}");

            loggedInAccount.History.Add($"Transferred {transferAmount:C} to {recipient.Name}");
            recipient.History.Add($"Received {transferAmount:C} from {loggedInAccount.Name}");

            transferCompleted = true;
        }
    }

    private static void ViewTransactionHistory(Account account)
    {
        Console.WriteLine($"{account.Name}'s Transaction History:");

        if (account.History.Count == 0)
        {
            Console.WriteLine("No transactions found.");
            return;
        }

        foreach (string transaction in account.History)
        {
            Console.WriteLine($" - {transaction}");
        }
    }

    private void ViewAllAccounts(Account loggedInAccount)
    {
        Console.WriteLine("All Accounts:");

        foreach (Account account in _accounts)
        {
            Console.WriteLine($" - {account.Name}: {account.Balance:C}");
        }

        loggedInAccount.History.Add("Viewed all accounts");
    }
}
