using BankSystem.Services.Helpers;

namespace BankSystem.Services.Models
{
    public class AccountOwner
    {
        public string FirstName { get; }
        public string LastName { get; }
        public string Email { get; }

        private readonly List<Accounts.BankAccount> _accounts;

        public AccountOwner(string firstName, string lastName, string email)
        {
            VerifyString(firstName, nameof(firstName));
            VerifyString(lastName, nameof(lastName));

            if (!email.IsEmailValid())
            {
                throw new ArgumentException("Invalid email format.", nameof(email));
            }

            this.FirstName = firstName;
            this.LastName = lastName;
            this.Email = email;
            this._accounts = [];
        }

        public override string ToString()
        {
            return $"{this.FirstName} {this.LastName}, {this.Email}.";
        }

        public void Add(Accounts.BankAccount account)
        {
            if (account != null)
            {
                if (account.AccountOwner != this)
                {
                    throw new InvalidOperationException("Account does not belong to this owner.");
                }

                this._accounts.Add(account);
            }
            else
            {
                throw new ArgumentNullException(nameof(account));
            }
        }

        public IReadOnlyList<Accounts.BankAccount> Accounts()
        {
            return this._accounts.AsReadOnly();
        }

        private static void VerifyString(string value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"{paramName} cannot be null or empty.", paramName);
            }
        }
    }
}
