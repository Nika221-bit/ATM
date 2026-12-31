namespace ATM.Domain.Models;

public abstract class User
{
    protected User()
    {
    }

    protected User(string accountNumber, string username, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
        {
            throw new ArgumentException("Account number is required.", nameof(accountNumber));
        }

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Username is required.", nameof(username));
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));
        }

        AccountNumber = accountNumber;
        Username = username;
        PasswordHash = passwordHash;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public int Id { get; private set; }

    public string AccountNumber { get; private set; } = null!;

    public string Username { get; private set; } = null!;

    public string PasswordHash { get; private set; } = null!;

    public DateTime CreatedAtUtc { get; private set; }
}
