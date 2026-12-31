using ATM.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace ATM.Infrastructure.Persistence;

public class AtmDbContext(DbContextOptions<AtmDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<ClientUser> ClientUsers => Set<ClientUser>();

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<LoanRequest> LoanRequests => Set<LoanRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var users = modelBuilder.Entity<User>();
        users.HasKey(user => user.Id);
        users.Property(user => user.AccountNumber).HasMaxLength(32).IsRequired();
        users.HasIndex(user => user.AccountNumber).IsUnique();
        users.Property(user => user.Username).HasMaxLength(100).IsRequired();
        users.HasIndex(user => user.Username).IsUnique();
        users.Property(user => user.PasswordHash).HasMaxLength(512).IsRequired();
        users.Property(user => user.CreatedAtUtc).IsRequired();
        users.HasDiscriminator<string>("Role")
            .HasValue<ClientUser>("Client")
            .HasValue<AdminUser>("Admin");

        var accounts = modelBuilder.Entity<Account>();
        accounts.HasKey(account => account.Id);
        accounts.Property(account => account.Balance).HasPrecision(18, 2).IsRequired();
        accounts.Property(account => account.CreatedAtUtc).IsRequired();
        accounts.HasOne(account => account.Owner)
            .WithOne(client => client.Account)
            .HasForeignKey<Account>(account => account.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        accounts.HasIndex(account => account.UserId).IsUnique();

        var loanRequests = modelBuilder.Entity<LoanRequest>();
        loanRequests.HasKey(request => request.Id);
        loanRequests.Property(request => request.Amount).HasPrecision(18, 2).IsRequired();
        loanRequests.Property(request => request.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        loanRequests.Property(request => request.RequestedAtUtc).IsRequired();
        loanRequests.HasOne(request => request.ClientUser)
            .WithMany(client => client.LoanRequests)
            .HasForeignKey(request => request.ClientUserId)
            .OnDelete(DeleteBehavior.Cascade);
        loanRequests.HasOne(request => request.ReviewedByAdminUser)
            .WithMany(admin => admin.ReviewedLoanRequests)
            .HasForeignKey(request => request.ReviewedByAdminUserId)
            .OnDelete(DeleteBehavior.NoAction);

        base.OnModelCreating(modelBuilder);
    }
}
