using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankSystem.EF.Entities;

[Table("account_cash_operation")]
public class AccountCashOperation
{
    [Key]
    [Column("account_cash_operation_id")]
    public int Id { get; set; }

    [ForeignKey("BankAccount")]
    [Column("bank_account_id")]
    public int BankAccountId { get; set; }

    [Required]
    [Column("amount", TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }

    [Required]
    [Column("operationDateTime")]
    public string operation_date_time { get; set; }

    [Column("note")]
    [MaxLength(250)]
    public string Note { get; set; }

    public BankAccount BankAccount { get; set; }
}
