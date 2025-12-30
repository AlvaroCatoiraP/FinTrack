using FinTrack.Models;

namespace FinTrack.ViewModels;

public class HomeDashboardVM
{
    public int Year { get; set; }
    public int Month { get; set; }

    public decimal TotalRevenus { get; set; }
    public decimal TotalDepenses { get; set; }
    public decimal Solde => TotalRevenus - TotalDepenses;

    public List<Transaction> DernieresTransactions { get; set; } = new();
}
