using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts
{
    public class SilverAccount : BankAccount
    {
        private const int SilverDepositCostPerPoint = 5;
        private const int SilverWithdrawCostPerPoint = 2;
        private const int SilverBalanceCostPerPoint = 100;

        public override decimal Overdraft => 2 * this.BonusPoints;

        // Constructors
        public SilverAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
            : base(owner, currencyCode, uniqueNumberGenerator)
        {
            // There is no need to call InitializeBalanceAndPoints because this constructor does not receive initialBalance.
        }

        public SilverAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
            : base(owner, currencyCode, numberGenerator)
        {
            // There is no need to call InitializeBalanceAndPoints because this constructor does not receive initialBalance.
        }

        public SilverAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
            : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
        {
            this.InitializeBalanceAndPoints(initialBalance);
        }

        public SilverAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
            : base(owner, currencyCode, numberGenerator, initialBalance)
        {
            this.InitializeBalanceAndPoints(initialBalance);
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
