using ExpenseTracker.Web.Models;

namespace ExpenseTracker.Web.Models.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Balance => TotalIncome - TotalExpense;
        public int TransactionCount { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public List<Transaction> RecentTransactions { get; set; } = new();
        public List<CategorySummary> ExpenseByCategory { get; set; } = new();
        public List<DailyTotal> DailyTotals { get; set; } = new();
    }

    public class CategorySummary
    {
        public string CategoryName { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public decimal Total { get; set; }
        public decimal Percentage { get; set; }
    }

    public class DailyTotal
    {
        public DateTime Date { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
    }
}
