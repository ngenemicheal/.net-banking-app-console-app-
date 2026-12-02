namespace banking_application.Models;

// A minimal model representing one bank account and its activity log.
public class Account
{
    public required string Name { get; set; }
    public decimal Balance { get; set; }
    public List<string> History { get; set; } = [];
}
