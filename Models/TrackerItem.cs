namespace PersonalTracker.Models
{
    // Blueprint for a single Task or Expense record
    public class TrackerItem
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;     // "Task" or "Expense"
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Amount { get; set; }                  // Always 0 for Tasks
        public DateTime Date { get; set; }
    }
}