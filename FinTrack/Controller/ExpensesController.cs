using FinTrack.Data;
using FinTrack.Models;
using FinTrack.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Controllers;

public class ExpensesController : Controller
{
    private readonly FinTrackDbContext _db;

    public ExpensesController(FinTrackDbContext db)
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

        var items = await _db.Transactions
            .AsNoTracking()
            .Include(t => t.Category)
            .Include(t => t.Person)
            .Where(t => t.Type == TransactionType.Depense && t.Date >= start && t.Date < end)
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        ViewBag.Year = y;
        ViewBag.Month = m;
        ViewBag.Total = items.Sum(t => t.Amount);

        return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
        var t = await _db.Transactions
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Person)
            .FirstOrDefaultAsync(x => x.Id == id && x.Type == TransactionType.Depense);

        if (t == null) return NotFound();
        return View(t);
    }

    public async Task<IActionResult> Create()
    {
        await FillSelectLists(TransactionType.Depense);
        return View(new TransactionFormVM());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionFormVM vm)
    {
        if (!ModelState.IsValid)
        {
            await FillSelectLists(TransactionType.Depense, vm.PersonId, vm.CategoryId);
            return View(vm);
        }

        var entity = new Transaction
        {
            Date = vm.Date,
            Type = TransactionType.Depense,
            Amount = vm.Amount,
            Note = vm.Note,
            PersonId = vm.PersonId,
            CategoryId = vm.CategoryId,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Transactions.Add(entity);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Dépense ajoutée.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var t = await _db.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.Type == TransactionType.Depense);
        if (t == null) return NotFound();

        var vm = new TransactionFormVM
        {
            Id = t.Id,
            Date = t.Date,
            Amount = t.Amount,
            Note = t.Note,
            PersonId = t.PersonId,
            CategoryId = t.CategoryId
        };

        await FillSelectLists(TransactionType.Depense, vm.PersonId, vm.CategoryId);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TransactionFormVM vm)
    {
        if (id != vm.Id) return BadRequest();

        var t = await _db.Transactions
            .FirstOrDefaultAsync(x => x.Id == id && x.Type == TransactionType.Depense);
        if (t == null) return NotFound();

        if (!ModelState.IsValid)
        {
            await FillSelectLists(TransactionType.Depense, vm.PersonId, vm.CategoryId);
            return View(vm);
        }

        t.Date = vm.Date;
        t.Amount = vm.Amount;
        t.Note = vm.Note;
        t.PersonId = vm.PersonId;
        t.CategoryId = vm.CategoryId;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Dépense modifiée.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var t = await _db.Transactions
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Person)
            .FirstOrDefaultAsync(x => x.Id == id && x.Type == TransactionType.Depense);

        if (t == null) return NotFound();
        return View(t);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var t = await _db.Transactions.FirstOrDefaultAsync(x => x.Id == id && x.Type == TransactionType.Depense);
        if (t == null) return NotFound();

        _db.Transactions.Remove(t);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Dépense supprimée.";
        return RedirectToAction(nameof(Index));
    }

    private async Task FillSelectLists(TransactionType type, int? selectedPerson = null, int? selectedCategory = null)
    {
        var persons = await _db.Persons.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        var categories = await _db.Categories
            .AsNoTracking()
            .Where(c => c.TypeScope == null || c.TypeScope == type)
            .OrderBy(c => c.Name)
            .ToListAsync();

        ViewBag.Persons = new SelectList(persons, "Id", "Name", selectedPerson);
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategory);
    }
}
