using System.ComponentModel.DataAnnotations;

namespace FinTrack.ViewModels;

public class TransactionFormVM
{
    public int? Id { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required]
    [Range(0.01, 999999999999.99)]
    public decimal Amount { get; set; }

    [StringLength(300)]
    public string? Note { get; set; }

    [Required]
    public int PersonId { get; set; }

    [Required]
    public int CategoryId { get; set; }
}
