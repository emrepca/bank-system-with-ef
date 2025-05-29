using BankSystem.Services.Generators;
using BankSystem.Services.Helpers;

namespace BankSystem.Services.Models.Accounts
{
    public abstract class BankAccount
    {
        private readonly List<AccountCashOperation> _operations;

        public string Number { get; }
        public decimal Balance { get; protected set; }
        public string CurrencyCode { get; }
        public AccountOwner AccountOwner { get; }
        public int BonusPoints { get; protected set; }
        public abstract decimal Overdraft { get; }

        protected BankAccount(AccountOwner accountOwner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator)
            : this(accountOwner, currencyCode, () => uniqueNumberGenerator.Generate(), 0)
        {
        }

        protected BankAccount(AccountOwner accountOwner, string currencyCode, Func<string> numberGenerator)
            : this(accountOwner, currencyCode, numberGenerator, 0)
        {
        }

        protected BankAccount(AccountOwner accountOwner, string currencyCode, IUniqueNumberGenerator uniqueNumberGenerator, decimal initialBalance)
            : this(accountOwner, currencyCode, () => uniqueNumberGenerator.Generate(), initialBalance)
        {
        }

        protected BankAccount(AccountOwner accountOwner, string currencyCode, Func<string> numberGenerator, decimal initialBalance)
        {
            ArgumentNullException.ThrowIfNull(accountOwner);
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                throw new ArgumentException("Currency code cannot be null or empty.", nameof(currencyCode));
            }
            if (!currencyCode.IsCurrencyValid())
            {
                throw new ArgumentException("Invalid currency code.", nameof(currencyCode));
            }
            if (initialBalance < 0)
            {
                throw new ArgumentException("Initial balance cannot be negative.", nameof(initialBalance));
            }

            this.AccountOwner = accountOwner;
            this.CurrencyCode = currencyCode;
#pragma warning disable CA1062 // Validate arguments of public methods
            this.Number = numberGenerator();
#pragma warning restore CA1062 // Validate arguments of public methods
            this.Balance = initialBalance;
            this._operations = [];

            if (initialBalance > 0)
            {
#pragma warning disable CA2214 // Do not call overridable methods in constructors
                this.BonusPoints += this.CalculateDepositRewardPoints(initialBalance);
#pragma warning restore CA2214 // Do not call overridable methods in constructors

                this._operations.Add(new AccountCashOperation(initialBalance, DateTime.Now, "Initial Deposit"));
            }

        }

        public IReadOnlyList<AccountCashOperation> GetAllOperations()
        {
            return this._operations.AsReadOnly();
        }

        public void Deposit(decimal amount, DateTime date, string note = "")
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be positive.", nameof(amount));
            }

            this.Balance += amount;
            this.BonusPoints += this.CalculateDepositRewardPoints(amount);
            this._operations.Add(new AccountCashOperation(amount, date, note));
        }

        public void Withdraw(decimal amount, DateTime date, string note = "")
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be positive.", nameof(amount));
            }

            if (this.Balance + this.Overdraft < amount)
            {
                throw new InvalidOperationException("Insufficient funds and overdraft limit exceeded.");
            }

            this.Balance -= amount;
            this.BonusPoints += this.CalculateWithdrawRewardPoints(amount);
            this._operations.Add(new AccountCashOperation(-amount, date, note));
        }

        protected abstract int CalculateDepositRewardPoints(decimal amount);
        protected abstract int CalculateWithdrawRewardPoints(decimal amount);
    }
}
