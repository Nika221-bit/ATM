namespace ATM.Domain.Models;

public class LoanRequest
{
    private LoanRequest()
    {
    }

    public LoanRequest(int clientUserId, decimal amount)
    {
        if (clientUserId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(clientUserId));
        }

        if (amount <= 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Loan amount must be greater than zero.");
        }

        ClientUserId = clientUserId;
        Amount = amount;
        Status = LoanRequestStatus.Pending;
        RequestedAtUtc = DateTime.UtcNow;
    }

    public int Id { get; private set; }

    public int ClientUserId { get; private set; }

    public decimal Amount { get; private set; }

    public LoanRequestStatus Status { get; private set; }

    public DateTime RequestedAtUtc { get; private set; }

    public DateTime? DecidedAtUtc { get; private set; }

    public int? ReviewedByAdminUserId { get; private set; }

    public ClientUser ClientUser { get; private set; } = null!;

    public AdminUser? ReviewedByAdminUser { get; private set; }

    public void Approve(AdminUser admin)
    {
        Decide(admin, LoanRequestStatus.Approved);
    }

    public void Reject(AdminUser admin)
    {
        Decide(admin, LoanRequestStatus.Rejected);
    }

    private void Decide(AdminUser admin, LoanRequestStatus decision)
    {
        ArgumentNullException.ThrowIfNull(admin);
        if (Status != LoanRequestStatus.Pending)
        {
            throw new InvalidOperationException("Only pending loan requests can be decided.");
        }

        if (decision == LoanRequestStatus.Approved)
        {
            if (ClientUser?.Account is null)
            {
                throw new InvalidOperationException("The client's account must be loaded before approving a loan.");
            }

            ClientUser.Account.Deposit(Amount);
        }

        Status = decision;
        ReviewedByAdminUser = admin;
        DecidedAtUtc = DateTime.UtcNow;
    }
}
