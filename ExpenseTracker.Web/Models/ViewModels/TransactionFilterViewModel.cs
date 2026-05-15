using ExpenseTracker.Web.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ExpenseTracker.Web.Models.ViewModels
{
    public class TransactionFilterViewModel
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? CategoryId { get; set; }
        public TransactionType? Type { get; set; }
        public string? Search { get; set; }

        public List<Transaction> Transactions { get; set; } = new();
        public SelectList? CategoryList { get; set; }

        public decimal TotalIncome { get; set; }
        public decimal TotalExpense { get; set; }
        public decimal Net => TotalIncome - TotalExpense;
    }
}
