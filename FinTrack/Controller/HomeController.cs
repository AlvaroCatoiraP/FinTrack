using FinTrack.Data;
using FinTrack.Models;
using FinTrack.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace FinTrack.Controllers
{
    public class HomeController : Controller
    {
        private readonly FinTrackDbContext _db;

        public HomeController(FinTrackDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(int? year, int? month)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var y = year ?? today.Year;
            var m = month ?? today.Month;

            var start = new DateOnly(y, m, 1);
            var end = start.AddMonths(1);

            var query = _db.Transactions
                .AsNoTracking()
                .Include(t => t.Category)
                .Include(t => t.Person)
                .Where(t => t.Date >= start && t.Date < end);

            var totalRevenus = await query
                .Where(t => t.Type == TransactionType.Revenu)
                .SumAsync(t => (decimal?)t.Amount) ?? 0m;

            var totalDepenses = await query
                .Where(t => t.Type == TransactionType.Depense)
                .SumAsync(t => (decimal?)t.Amount) ?? 0m;

            var latest = await query
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.Id)
                .Take(8)
                .ToListAsync();

            var vm = new HomeDashboardVM
            {
                Year = y,
                Month = m,
                TotalRevenus = totalRevenus,
                TotalDepenses = totalDepenses,
                DernieresTransactions = latest
            };

            return View(vm);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
