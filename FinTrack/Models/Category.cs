using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace FinTrack.Models;

public class Category
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    // Optionnel : si tu veux limiter une catégorie à un type
    public TransactionType? TypeScope { get; set; }  // null = utilisable pour les deux

    // Navigation
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
