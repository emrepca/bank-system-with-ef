using Microsoft.EntityFrameworkCore;

namespace BankSystem.EF.Entities;

public class BankContext : DbContext
{
    public BankContext(DbContextOptions<BankContext> options) : base(options)
    {
    }

    public DbSet<AccountOwner> AccountOwners { get; set; }
    public DbSet<BankAccount> BankAccounts { get; set; }
    public DbSet<AccountCashOperation> AccountCashOperations { get; set; }
    public DbSet<CurrencyCode> CurrencyCodes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Additional configurations can be made with the Fluent API, but since Data Ann Octations are used, not much may be needed here.
        throw new NotSupportedException("This method is not supported in this context.");
    }
}
