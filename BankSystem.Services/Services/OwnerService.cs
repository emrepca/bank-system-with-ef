using BankSystem.EF.Entities;
using BankSystem.Services.Models;

namespace BankSystem.Services.Services
{
    public class OwnerService : BaseService
    {
        public OwnerService(BankContext context) : base(context)
        {
        }

        public IReadOnlyList<AccountOwnerTotalBalanceModel> GetAccountOwnersTotalBalance()
        {
            var result = this._context.AccountOwners
                .SelectMany(ao => ao.BankAccounts
                    .GroupBy(ba => new { ao.Id, ao.FirstName, ao.LastName, ba.CurrencyCode.Code })
                    .Select(group => new AccountOwnerTotalBalanceModel
                    {
                        AccountOwnerId = group.Key.Id,
                        FirstName = group.Key.FirstName,
                        LastName = group.Key.LastName,
                        CurrencyCode = group.Key.Code,
                        Total = (decimal)group.Sum(ba => (double)ba.Balance)
                    })
                )
                .OrderByDescending(model => model.Total)
                .ToList();

            return result.AsReadOnly();
        }
    }
}
