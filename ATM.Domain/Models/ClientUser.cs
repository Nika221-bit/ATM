namespace ATM.Domain.Models;

public class ClientUser : User
{
    private ClientUser()
    {
    }

    public ClientUser(string accountNumber, string username, string passwordHash, decimal openingBalance = 0m)
        : base(accountNumber, username, passwordHash)
    {
        Account = new Account(openingBalance);
    }

    public Account Account { get; private set; } = null!;

    public ICollection<LoanRequest> LoanRequests { get; private set; } = new List<LoanRequest>();
}
