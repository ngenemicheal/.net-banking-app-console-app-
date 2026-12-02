using banking_application;
using banking_application.Services;

// Keep the entry point small so the main application flow lives in one focused class.
AccountStorage storage = new("accounts.json");
BankingApp app = new(storage);

app.Run();
