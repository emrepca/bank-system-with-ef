using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankSystem.EF.Entities;

[Table("bank_account")]
public class BankAccount
{
    [Key]
    [Column("bank_account_id")]
    public int Id { get; set; }

    [ForeignKey("AccountOwner")]
    [Column("account_owner_id")]
    public int AccountOwnerId { get; set; }

    [Required]
    [Column("account_number")]
    [MaxLength(50)]
    public string Number { get; set; }

    [Required]
    [Column("balance", TypeName = "decimal(18, 2)")]
    public decimal Balance { get; set; }

    [ForeignKey("CurrencyCode")]
    [Column("currency_code_id")]
    public int CurrencyCodeId { get; set; }

    [Required]
    [Column("bonus_points")]
    public int BonusPoints { get; set; }

    [Required]
    [Column("overdraft", TypeName = "decimal(18, 2)")]
    public decimal Overdraft { get; set; }

    public AccountOwner AccountOwner { get; set; }
    public CurrencyCode CurrencyCode { get; set; }
    public ICollection<AccountCashOperation> AccountCashOperations { get; set; } = [];
}
