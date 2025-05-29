using BankSystem.EF.Entities;
using Microsoft.EntityFrameworkCore;
using BankSystem.Services.Models;

namespace BankSystem.Services.Services
{
    public class AccountService : BaseService
    {
        public AccountService(BankContext context) : base(context)
        {
        }

        public IReadOnlyList<BankAccountFullInfoModel> GetBankAccountsFullInfo()
        {
            var result = this._context.BankAccounts
                .Include(ba => ba.AccountOwner)
                .Include(ba => ba.CurrencyCode)
                .Select(ba => new BankAccountFullInfoModel
                {
                    BankAccountId = ba.Id,
                    FirstName = ba.AccountOwner.FirstName,
                    LastName = ba.AccountOwner.LastName,
                    AccountNumber = ba.Number,
                    Balance = ba.Balance,
                    CurrencyCode = ba.CurrencyCode.Code,
                    BonusPoints = ba.BonusPoints
                })
                .ToList();

            return result.AsReadOnly();
        }
    }
}
