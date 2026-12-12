using PersonalTracker.Models;

namespace PersonalTracker.Extensions
{
    public static class TrackerItemExtensions
    {
        public static decimal TotalExpenseAmount(this IEnumerable<TrackerItem> items)
        {
            return items
                .Where(item => item.Type.Equals("Expense", StringComparison.OrdinalIgnoreCase))
                .Sum(item => item.Amount);
        }
    }
}
