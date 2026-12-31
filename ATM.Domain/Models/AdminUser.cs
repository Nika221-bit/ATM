namespace ATM.Domain.Models;

public class AdminUser : User
{
    private AdminUser()
    {
    }

    public AdminUser(string accountNumber, string username, string passwordHash)
        : base(accountNumber, username, passwordHash)
    {
    }

    public ICollection<LoanRequest> ReviewedLoanRequests { get; private set; } = new List<LoanRequest>();
}
