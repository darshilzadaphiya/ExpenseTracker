using System.Diagnostics;
using ExpenseTracker.Web.Data;
using ExpenseTracker.Web.Models;
using ExpenseTracker.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ApplicationDbContext db,
            UserManager<ApplicationUser> userManager,
            ILogger<HomeController> logger)
        {
            _db = db;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index(DateTime? from, DateTime? to)
        {
            var userId = _userManager.GetUserId(User)!;

            // Seed default categories on first visit.
            await CategorySeeder.EnsureSeededAsync(_db, userId);

            var today = DateTime.Today;
            var fromDate = from ?? new DateTime(today.Year, today.Month, 1);
            var toDate = to ?? today;

            var txQuery = _db.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId
                         && t.Date >= fromDate
                         && t.Date <= toDate);

            var transactions = await txQuery.ToListAsync();

            var totalIncome = transactions
                .Where(t => t.Category!.Type == TransactionType.Income)
                .Sum(t => t.Amount);
            var totalExpense = transactions
                .Where(t => t.Category!.Type == TransactionType.Expense)
                .Sum(t => t.Amount);

            var expenseByCategory = transactions
                .Where(t => t.Category!.Type == TransactionType.Expense)
                .GroupBy(t => new { t.Category!.Name, t.Category.Icon })
                .Select(g => new CategorySummary
                {
                    CategoryName = g.Key.Name,
                    Icon = g.Key.Icon,
                    Total = g.Sum(t => t.Amount),
                    Percentage = totalExpense == 0 ? 0 : Math.Round(g.Sum(t => t.Amount) / totalExpense * 100, 1)
                })
                .OrderByDescending(c => c.Total)
                .ToList();

            var dailyTotals = transactions
                .GroupBy(t => t.Date.Date)
                .Select(g => new DailyTotal
                {
                    Date = g.Key,
                    Income = g.Where(t => t.Category!.Type == TransactionType.Income).Sum(t => t.Amount),
                    Expense = g.Where(t => t.Category!.Type == TransactionType.Expense).Sum(t => t.Amount)
                })
                .OrderBy(d => d.Date)
                .ToList();

            var recent = await _db.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.CreatedAt)
                .Take(5)
                .ToListAsync();

            var vm = new DashboardViewModel
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                TransactionCount = transactions.Count,
                FromDate = fromDate,
                ToDate = toDate,
                RecentTransactions = recent,
                ExpenseByCategory = expenseByCategory,
                DailyTotals = dailyTotals
            };

            return View(vm);
        }

        [AllowAnonymous]
        public IActionResult Privacy() => View();

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
