using BankSystem.Services.Generators;

namespace BankSystem.Services.Models.Accounts
{
    public class GoldAccount : BankAccount
    {
        private const int GoldDepositCostPerPoint = 10;
        private const int GoldWithdrawCostPerPoint = 5;
        private const int GoldBalanceCostPerPoint = 5;

        public override decimal Overdraft => 3 * this.BonusPoints;

        public GoldAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
            : base(owner, currencyCode, uniqueNumberGenerator)
        {
            // There is no need to call InitializeBalanceAndPoints because this constructor does not receive initialBalance.
        }

        public GoldAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator)
            : base(owner, currencyCode, numberGenerator)
        {
            // There is no need to call InitializeBalanceAndPoints because this constructor does not receive initialBalance.
        }

        public GoldAccount(AccountOwner owner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
            : base(owner, currencyCode, uniqueNumberGenerator, initialBalance)
        {
            this.InitializeBalanceAndPoints(initialBalance);
        }

        public GoldAccount(AccountOwner owner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
            : base(owner, currencyCode, numberGenerator, initialBalance)
        {
            this.InitializeBalanceAndPoints(initialBalance);
        }

        protected override int CalculateDepositRewardPoints(decimal amount)
        {
            return (int)Math.Max(Math.Floor(this.Balance / GoldBalanceCostPerPoint) + Math.Ceiling(amount / GoldDepositCostPerPoint), 0);
        }

        protected override int CalculateWithdrawRewardPoints(decimal amount)
        {
            return (int)Math.Max(Math.Ceiling(this.Balance / GoldBalanceCostPerPoint) + Math.Ceiling(amount / GoldWithdrawCostPerPoint), 0);
        }
    }
}
