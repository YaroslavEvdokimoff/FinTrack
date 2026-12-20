using System.Collections.Generic;
using System.Linq;
using FinTrack.Models;

namespace FinTrack.Services;

public class AnalyticsService
{
    public Dictionary<string, decimal> GetTopExpenseCategories(IEnumerable<Transaction> transactions, int topCount = 3)
    {
        return transactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.Category)
            .OrderByDescending(g => g.Sum(t => t.Amount))
            .Take(topCount)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
    }

    public decimal GetAverageExpense(IEnumerable<Transaction> transactions)
    {
        var expenses = transactions.Where(t => t.Type == TransactionType.Expense);
        return expenses.Any() ? expenses.Average(t => t.Amount) : 0m;
    }
}
