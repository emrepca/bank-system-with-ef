using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts
{
    public class StandardAccount : BankAccount
    {
        private const int StandardBalanceCostPerPoint = 100;

        public override decimal Overdraft => 0;

        // Constructors
        public StandardAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
            : base(owner, currencyCode, uniqueNumberGenerator)
        {
            // There is no need to call InitializeBalanceAndPoints because this constructor does not receive initialBalance.
        }

        public StandardAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
            : base(owner, currencyCode, numberGenerator)
        {
            // There is no need to call InitializeBalanceAndPoints because this constructor does not receive initialBalance.
        }

        public StandardAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
            : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
        {
            this.InitializeBalanceAndPoints(initialBalance);
        }

        public StandardAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
            : base(owner, currencyCode, numberGenerator, initialBalance)
        {
            this.InitializeBalanceAndPoints(initialBalance);
        }

        protected override int CalculateDepositRewardPoints(decimal amount)
        {
            return (int)Math.Max(Math.Floor(this.Balance / StandardBalanceCostPerPoint), 0);
        }

        protected override int CalculateWithdrawRewardPoints(decimal amount)
        {
            return (int)Math.Max(Math.Floor(this.Balance / StandardBalanceCostPerPoint), 0);
        }
    }
}
