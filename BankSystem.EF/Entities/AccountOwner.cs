using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankSystem.EF.Entities;

[Table("account_owner")]
public class AccountOwner
{
    [Key]
    [Column("account_owner_id")]
    public int Id { get; set; }

    [Required]
    [Column("first_name")]
    [MaxLength(50)]
    public string FirstName { get; set; }

    [Required]
    [Column("last_name")]
    [MaxLength(50)]
    public string LastName { get; set; }

    [Required]
    [Column("email")]
    [MaxLength(100)]
    public string Email { get; set; }

    public ICollection<BankAccount> BankAccounts { get; set; } = [];
}
