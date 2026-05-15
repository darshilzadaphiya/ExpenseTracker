using ExpenseTracker.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Web.Data
{
    public static class CategorySeeder
    {
        private static readonly (string Name, string Icon, TransactionType Type)[] Defaults = new[]
        {
            ("Food & Dining",   "🍔", TransactionType.Expense),
            ("Transportation",  "🚗", TransactionType.Expense),
            ("Shopping",        "🛍️", TransactionType.Expense),
            ("Bills & Utilities","💡", TransactionType.Expense),
            ("Entertainment",   "🎬", TransactionType.Expense),
            ("Health",          "🏥", TransactionType.Expense),
            ("Education",       "📚", TransactionType.Expense),
            ("Other Expense",   "📦", TransactionType.Expense),
            ("Salary",          "💼", TransactionType.Income),
            ("Freelance",       "💻", TransactionType.Income),
            ("Investment",      "📈", TransactionType.Income),
            ("Other Income",    "💰", TransactionType.Income),
        };

        public static async Task EnsureSeededAsync(ApplicationDbContext db, string userId)
        {
            var hasAny = await db.Categories.AnyAsync(c => c.UserId == userId);
            if (hasAny) return;

            var toAdd = Defaults.Select(d => new Category
            {
                Name = d.Name,
                Icon = d.Icon,
                Type = d.Type,
                UserId = userId
            });

            await db.Categories.AddRangeAsync(toAdd);
            await db.SaveChangesAsync();
        }
    }
}
