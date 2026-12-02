using System.Text.Json;
using banking_application.Models;

namespace banking_application.Services;

// This service handles loading and saving account data from the JSON file.
public class AccountStorage
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public AccountStorage(string filePath)
    {
        _filePath = filePath;
    }

    public List<Account> LoadAccounts()
    {
        if (File.Exists(_filePath))
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Account>>(json) ?? [];
        }

        File.WriteAllText(_filePath, "[]");
        return [];
    }

    public void SaveAccounts(List<Account> accounts)
    {
        string json = JsonSerializer.Serialize(accounts, SerializerOptions);
        File.WriteAllText(_filePath, json);
    }
}
