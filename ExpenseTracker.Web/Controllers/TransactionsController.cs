using ExpenseTracker.Web.Data;
using ExpenseTracker.Web.Models;
using ExpenseTracker.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Web.Controllers
{
    [Authorize]
    public class TransactionsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public TransactionsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // GET: /Transactions
        public async Task<IActionResult> Index(TransactionFilterViewModel filter)
        {
            var userId = _userManager.GetUserId(User)!;
            await CategorySeeder.EnsureSeededAsync(_db, userId);

            var query = _db.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId);

            if (filter.FromDate.HasValue)
                query = query.Where(t => t.Date >= filter.FromDate.Value);

            if (filter.ToDate.HasValue)
                query = query.Where(t => t.Date <= filter.ToDate.Value);

            if (filter.CategoryId.HasValue)
                query = query.Where(t => t.CategoryId == filter.CategoryId.Value);

            if (filter.Type.HasValue)
                query = query.Where(t => t.Category!.Type == filter.Type.Value);

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var s = filter.Search.Trim();
                query = query.Where(t => (t.Note != null && t.Note.Contains(s))
                                      || t.Category!.Name.Contains(s));
            }

            filter.Transactions = await query
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.CreatedAt)
                .ToListAsync();

            filter.TotalIncome = filter.Transactions
                .Where(t => t.Category!.Type == TransactionType.Income)
                .Sum(t => t.Amount);
            filter.TotalExpense = filter.Transactions
                .Where(t => t.Category!.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            filter.CategoryList = new SelectList(
                await _db.Categories.Where(c => c.UserId == userId).OrderBy(c => c.Name).ToListAsync(),
                "Id", "Name", filter.CategoryId);

            return View(filter);
        }

        // GET: /Transactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var userId = _userManager.GetUserId(User)!;

            var transaction = await _db.Transactions
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

            if (transaction == null) return NotFound();
            return View(transaction);
        }

        // GET: /Transactions/Create
        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User)!;
            await CategorySeeder.EnsureSeededAsync(_db, userId);
            await PopulateCategoriesAsync(userId);
            return View(new Transaction { Date = DateTime.Today });
        }

        // POST: /Transactions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Amount,CategoryId,Note,Date")] Transaction transaction)
        {
            var userId = _userManager.GetUserId(User)!;

            // UserId is set server-side from the logged-in user, NOT from the form,
            // so clear any validation error for it before checking ModelState.IsValid.
            ModelState.Remove(nameof(Transaction.UserId));

            // Verify the chosen category belongs to this user.
            var validCategory = await _db.Categories
                .AnyAsync(c => c.Id == transaction.CategoryId && c.UserId == userId);
            if (!validCategory)
                ModelState.AddModelError(nameof(Transaction.CategoryId), "Please select a valid category.");

            if (ModelState.IsValid)
            {
                transaction.UserId = userId;
                transaction.CreatedAt = DateTime.UtcNow;
                _db.Add(transaction);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Transaction added.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateCategoriesAsync(userId, transaction.CategoryId);
            return View(transaction);
        }

        // GET: /Transactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var userId = _userManager.GetUserId(User)!;

            var transaction = await _db.Transactions
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (transaction == null) return NotFound();

            await PopulateCategoriesAsync(userId, transaction.CategoryId);
            return View(transaction);
        }

        // POST: /Transactions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Amount,CategoryId,Note,Date")] Transaction transaction)
        {
            if (id != transaction.Id) return NotFound();
            var userId = _userManager.GetUserId(User)!;

            ModelState.Remove(nameof(Transaction.UserId));

            var existing = await _db.Transactions
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (existing == null) return NotFound();

            var validCategory = await _db.Categories
                .AnyAsync(c => c.Id == transaction.CategoryId && c.UserId == userId);
            if (!validCategory)
                ModelState.AddModelError(nameof(Transaction.CategoryId), "Please select a valid category.");

            if (ModelState.IsValid)
            {
                existing.Amount = transaction.Amount;
                existing.CategoryId = transaction.CategoryId;
                existing.Note = transaction.Note;
                existing.Date = transaction.Date;

                try
                {
                    await _db.SaveChangesAsync();
                    TempData["Success"] = "Transaction updated.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    return NotFound();
                }
                return RedirectToAction(nameof(Index));
            }

            await PopulateCategoriesAsync(userId, transaction.CategoryId);
            return View(transaction);
        }

        // GET: /Transactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var userId = _userManager.GetUserId(User)!;

            var transaction = await _db.Transactions
                .Include(t => t.Category)
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (transaction == null) return NotFound();
            return View(transaction);
        }

        // POST: /Transactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var transaction = await _db.Transactions
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
            if (transaction != null)
            {
                _db.Transactions.Remove(transaction);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Transaction deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCategoriesAsync(string userId, object? selected = null)
        {
            var categories = await _db.Categories
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Type)
                .ThenBy(c => c.Name)
                .Select(c => new
                {
                    c.Id,
                    DisplayName = (c.Type == TransactionType.Income ? "[Income] " : "[Expense] ") + c.Name
                })
                .ToListAsync();

            ViewBag.Categories = new SelectList(categories, "Id", "DisplayName", selected);
        }
    }
}
