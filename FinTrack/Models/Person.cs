using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace FinTrack.Models;

public class Person
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    // Navigation
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
