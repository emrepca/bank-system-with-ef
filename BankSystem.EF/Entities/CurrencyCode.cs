using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankSystem.EF.Entities;

[Table("currency_code")]
public class CurrencyCode
{
    [Key]
    [Column("currency_code_id")]
    public int Id { get; set; }

    [Required]
    [Column("code")]
    [MaxLength(3)]
    public string Code { get; set; }

    [Required]
    [Column("name")]
    [MaxLength(50)]
    public string Name { get; set; }

    public ICollection<BankAccount> BankAccounts { get; set; } = [];
}
