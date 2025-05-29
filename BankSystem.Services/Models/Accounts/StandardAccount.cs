namespace BankSystem.Services.Models.Accounts
{
    public class StandardAccount : BankAccount
    {
        private const int StandardBalanceCostPerPoint = 100;

        public override decimal Overdraft => 0;

        public StandardAccount(AccountOwner owner, string currencyCode, Generators.IUniqueNumberGenerator uniqueNumberGenerator)
            : base(owner, currencyCode, uniqueNumberGenerator)
        {
        }

        public StandardAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
            : base(owner, currencyCode, numberGenerator)
        {
        }

        public StandardAccount(AccountOwner owner, string currencyCode, Generators.IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
            : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
        {
        }

        public StandardAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
            : base(owner, currencyCode, numberGenerator, initialBalance)
        {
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
