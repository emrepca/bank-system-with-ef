namespace BankSystem.Services.Models.Accounts
{
    public class SilverAccount : BankAccount
    {
        private const int SilverDepositCostPerPoint = 5;
        private const int SilverWithdrawCostPerPoint = 2;
        private const int SilverBalanceCostPerPoint = 100;

        public override decimal Overdraft => 2 * this.BonusPoints;

        // Constructors
        public SilverAccount(AccountOwner owner, string currencyCode, Generators.IUniqueNumberGenerator uniqueNumberGenerator)
            : base(owner, currencyCode, uniqueNumberGenerator)
        {
        }

        public SilverAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
            : base(owner, currencyCode, numberGenerator)
        {
        }

        public SilverAccount(AccountOwner owner, string currencyCode, Generators.IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
            : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
        {
        }

        public SilverAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
            : base(owner, currencyCode, numberGenerator, initialBalance)
        {
        }

        protected override int CalculateDepositRewardPoints(decimal amount)
        {
            return (int)Math.Max(Math.Floor(this.Balance / SilverBalanceCostPerPoint) + Math.Floor(amount / SilverDepositCostPerPoint), 0);
        }

        protected override int CalculateWithdrawRewardPoints(decimal amount)
        {
            return (int)Math.Max(Math.Floor(this.Balance / SilverBalanceCostPerPoint) + Math.Floor(amount / SilverWithdrawCostPerPoint), 0);
        }
    }
}
