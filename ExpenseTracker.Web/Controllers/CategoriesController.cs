using ExpenseTracker.Web.Data;
using ExpenseTracker.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Web.Controllers
{
    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public CategoriesController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            await CategorySeeder.EnsureSeededAsync(_db, userId);

            var categories = await _db.Categories
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Type)
                .ThenBy(c => c.Name)
                .ToListAsync();

            return View(categories);
        }

        public IActionResult Create() => View(new Category());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Icon,Type")] Category category)
        {
            var userId = _userManager.GetUserId(User)!;

            // UserId is set server-side, not from the form.
            ModelState.Remove(nameof(Category.UserId));

            if (await _db.Categories.AnyAsync(c => c.UserId == userId && c.Name == category.Name))
                ModelState.AddModelError(nameof(Category.Name), "A category with this name already exists.");

            if (ModelState.IsValid)
            {
                category.UserId = userId;
                _db.Add(category);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Category created.";
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var userId = _userManager.GetUserId(User)!;
            var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Icon,Type")] Category category)
        {
            if (id != category.Id) return NotFound();
            var userId = _userManager.GetUserId(User)!;

            ModelState.Remove(nameof(Category.UserId));

            var existing = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            if (existing == null) return NotFound();

            if (await _db.Categories.AnyAsync(c => c.UserId == userId && c.Name == category.Name && c.Id != id))
                ModelState.AddModelError(nameof(Category.Name), "Another category with this name already exists.");

            if (ModelState.IsValid)
            {
                existing.Name = category.Name;
                existing.Icon = category.Icon;
                existing.Type = category.Type;
                await _db.SaveChangesAsync();
                TempData["Success"] = "Category updated.";
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var userId = _userManager.GetUserId(User)!;
            var category = await _db.Categories
                .Include(c => c.Transactions)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var category = await _db.Categories
                .Include(c => c.Transactions)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (category == null) return RedirectToAction(nameof(Index));

            if (category.Transactions.Any())
            {
                TempData["Error"] = "Cannot delete a category that has transactions. Reassign or delete them first.";
                return RedirectToAction(nameof(Index));
            }

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Category deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
