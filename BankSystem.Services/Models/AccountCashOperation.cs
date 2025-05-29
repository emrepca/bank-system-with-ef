using System.ComponentModel.DataAnnotations.Schema;

namespace BankSystem.Services.Models
{
    public class AccountCashOperation
    {
        [Column("amount")]
        public decimal Amount { get; }
        [Column("date")]
        public DateTime Date { get; }
        [Column("note")]
        public string Note { get; }

        public AccountCashOperation(decimal amount, DateTime date, string note)
        {
            this.Amount = amount;
            this.Date = date;
            this.Note = note;
        }

        public override string ToString()
        {
            string operationText;
            if (this.Amount >= 0)
            {
                operationText = "Credited to account";
            }
            else
            {
                operationText = "Debited from account";
            }

            return $"{this.Date:MM/dd/yyyy HH:mm:ss} {this.Note} : {operationText} {this.Amount}.";
        }

    }
}
