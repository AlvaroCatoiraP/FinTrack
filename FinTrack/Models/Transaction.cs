using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinTrack.Models;

public class Transaction
{
    public int Id { get; set; }

    [Required]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required]
    public TransactionType Type { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, 999999999999.99)]
    public decimal Amount { get; set; }

    [StringLength(300)]
    public string? Note { get; set; }

    // FK Person
    [Required]
    public int PersonId { get; set; }
    public Person? Person { get; set; }

    // FK Category
    [Required]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    // Bonus pratique : date de création
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
