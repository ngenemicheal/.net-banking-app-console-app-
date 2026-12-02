# Banking Application

This project is a small C# console application that simulates a basic bank account management system. It is still intentionally simple, but it has now been lightly refactored so each file has one clear responsibility. The result stays beginner-friendly while being much easier to read than having every concern inside one large `Program.cs`.

## What the application does

The application lets a user:

- log in with an account name
- automatically create a new account if the name does not exist
- check their current balance
- deposit money
- withdraw money
- transfer money to another account
- view their own transaction history
- view all accounts
- save data to `accounts.json` when exiting

## Learning goals this project covers

This project is a solid practice example for:

- console input and output
- top-level statements in C#
- classes and objects
- lists and collections
- helper methods
- separating responsibilities into small files
- reading and writing JSON with `System.Text.Json`
- simple validation and business rules

It is still not trying to be a real banking system. It is a learning app that shows how code can evolve from "everything in one file" into a cleaner shape without becoming over-engineered.

## Project structure

The project is now organized like this:

- `Program.cs`
  The entry point. It creates the storage service, creates the app, and starts it.

- `BankingApp.cs`
  Contains the main console workflow: login, menu loop, and account operations.

- `Models/Account.cs`
  Defines the `Account` model used throughout the app.

- `Helpers/InputHelper.cs`
  Contains reusable input-validation helper methods for console input.

- `Services/AccountStorage.cs`
  Handles loading from and saving to `accounts.json`.

- `accounts.json`
  Stores account names, balances, and transaction history between runs.

- `banking-application.csproj`
  The project definition file.

## Refactor summary

Originally, the application logic, validation, model, and JSON persistence all lived in a single file. The refactor keeps the behavior the same, but splits the code into small parts:

- the model lives in its own file
- JSON persistence lives in a storage service
- console validation lives in a helper class
- the main menu flow lives in `BankingApp`
- `Program.cs` stays very small

This is a useful middle ground for learning because it improves readability without introducing architecture that would feel too heavy for a small console app.

## How the application works

### 1. Startup

The application starts in `Program.cs`.

It creates:

- an `AccountStorage` instance for `accounts.json`
- a `BankingApp` instance

Then it calls `Run()` on `BankingApp`.

### 2. Loading account data

`AccountStorage` is responsible for persistence.

When the app starts:

- if `accounts.json` exists, it reads the file and deserializes it into `List<Account>`
- if the file does not exist, it creates the file with `[]` and returns an empty list

When the user exits through the menu:

- the current in-memory account list is serialized back to JSON
- the file is updated

### 3. Login flow

Inside `BankingApp.Run()`, the user is asked for an account name.

- if the account already exists, the user logs into it
- if the account does not exist, a new account is created with a zero balance

This keeps the experience simple and avoids adding passwords or separate registration steps.

### 4. Menu loop

After login, the app repeatedly shows this menu:

1. Check Balance
2. Deposit
3. Withdraw
4. Transfer Funds
5. View Transaction History
6. View All Accounts
7. Exit Menu

The loop continues until the user selects option `7`.

## Main features

### Check Balance

Shows the current user's balance and records that action in the account history.

### Deposit

Prompts the user for an amount.

The deposit only succeeds if the value:

- can be parsed as a number
- is greater than zero

When successful:

- the balance increases
- a history entry is added

If the input is invalid, the app asks whether the user wants to retry.

### Withdraw

Prompts the user for an amount and checks:

- it is a valid number
- it is greater than zero
- the account has enough funds

When successful:

- the balance decreases
- a history entry is added

If the balance is too low or the input is invalid, the app offers a retry.

### Transfer Funds

Allows the logged-in user to send money to another account.

The transfer only succeeds if:

- the recipient account exists
- the recipient is not the same as the sender
- the amount is valid and positive
- the sender has enough balance

When successful:

- the sender's balance is reduced
- the recipient's balance is increased
- both accounts receive a history entry

### View Transaction History

Displays the logged-in user's activity history. If there are no entries yet, the application shows `No transactions found.`

### View All Accounts

Displays all account names and balances currently loaded in memory. This is useful for a small learning app, even though a real banking app would not expose every account like this.

### Exit

On exit, the app saves account data to `accounts.json` and ends the menu loop.

## Key classes and responsibilities

### `Program`

`Program.cs` now only wires together the main components:

- create storage
- create app
- run app

This makes the entry point easy to understand at a glance.

### `BankingApp`

This is the main application class.

Its job is to:

- load the account list from storage
- log in the user
- display the menu
- execute account operations
- save data on exit

It acts as the coordinator for the app.

### `Account`

The `Account` model contains:

- `Name`
- `Balance`
- `History`

This is intentionally minimal and easy to understand.

### `InputHelper`

`InputHelper` contains reusable validation logic:

- `IsValidNumber`
- `IsPositiveNumber`
- `TryGetPositiveAmount`
- `AskToRetry`

This keeps repeated validation code out of the menu logic.

### `AccountStorage`

`AccountStorage` handles file persistence:

- load JSON into account objects
- create the JSON file if missing
- save accounts back to disk

This keeps serialization code separate from user interaction code.

## Data format

Data is saved in `accounts.json` using a structure like this:

```json
[
  {
    "Name": "Micheal",
    "Balance": 26000,
    "History": [
      "Deposited $5,000.00",
      "Withdrew $1,500.00"
    ]
  }
]
```

This file is easy to inspect manually, which is useful for a learning project.

## How to run the project

From the project folder:

```bash
dotnet run
```

To build without running:

```bash
dotnet build
```

You need a .NET SDK installed that supports the target framework in `banking-application.csproj`.

## Example console flow

```text
Welcome to the Bank Account Management System!
Enter your account name: Sarah
Welcome, Sarah!

1. Check Balance
2. Deposit
3. Withdraw
4. Transfer Funds
5. View Transaction History
6. View All Accounts
7. Exit Menu
Please select an option:
```

## Design choices

This project is intentionally simple, and the refactor respects that.

What it does:

- separates files by responsibility
- keeps the console workflow straightforward
- keeps JSON persistence simple
- makes the main app flow easier to follow

What it does not do:

- introduce a database
- add authentication
- add dependency injection containers
- introduce Clean Architecture layers
- try to behave like a production banking system

That balance is a good fit for a beginner or early-intermediate learning project.

## Current limitations

This is still a simple learning application, so it has deliberate limitations:

- users are identified only by account name
- there is no password or security model
- all data is stored in a local JSON file
- data is saved when the user exits through the menu
- transaction history is stored as plain strings
- all account balances are visible from the menu

These limitations are acceptable here because the goal is learning core programming concepts, not building a real secure banking product.

## Why this is a good stopping point

This version is a nice place to finish the project because it now shows both:

- how to build a simple console app
- how to refactor that app into a cleaner structure

So you get practice with both implementation and code organization, without stretching the project into something much larger than it needs to be.
