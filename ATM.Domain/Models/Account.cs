namespace ATM.Domain.Models;

public class Account
{
    private Account()
    {
    }

    public Account(decimal openingBalance = 0m)
    {
        if (openingBalance < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(openingBalance), "Opening balance cannot be negative.");
        }

        Balance = openingBalance;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public int Id { get; private set; }

    public int UserId { get; private set; }

    public decimal Balance { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public ClientUser? Owner { get; private set; }

    public void Deposit(decimal amount)
    {
        ValidatePositiveAmount(amount);
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        ValidatePositiveAmount(amount);
        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient account balance.");
        }

        Balance -= amount;
    }

    private static void ValidatePositiveAmount(decimal amount)
    {
        if (amount <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }
    }
}
