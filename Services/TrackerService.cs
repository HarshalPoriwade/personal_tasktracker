using PersonalTracker.Exceptions;
using PersonalTracker.Interfaces;
using PersonalTracker.Models;

namespace PersonalTracker.Services
{
    // Handles all core operations for tasks and expenses.
    public class TrackerService
    {
        private readonly List<TrackerItem> _records;
        private readonly IStorageService<TrackerItem> _storageService;

        public TrackerService(IStorageService<TrackerItem> storageService)
        {
            _storageService = storageService;
            // Automatically load previously saved records when the app starts.
            _records = _storageService.LoadRecords();
        }

        public TrackerItem AddRecord(string type, string title, string category, decimal amount, DateTime date)
        {
            // Tasks do not have a cost, so force Amount to 0 for Task records.
            decimal finalAmount = amount;
            if (type == "Task")
            {
                finalAmount = 0;
            }

            TrackerItem newItem = new TrackerItem
            {
                Id = GenerateNextId(),
                Type = type,
                Title = title,
                Category = category,
                Amount = finalAmount,
                Date = date
            };

            _records.Add(newItem);
            _storageService.SaveRecords(_records);
            return newItem;
        }

        public List<TrackerItem> ViewRecords()
        {
            // Return a copy of the list so external code cannot alter _records directly.
            return new List<TrackerItem>(_records);
        }

        public List<TrackerItem> SearchRecords(string keyword)
        {
            return _records
                .Where(item => item.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                            || item.Category.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public bool DeleteRecord(int id)
        {
            TrackerItem? itemToDelete = null;

            foreach (TrackerItem item in _records)
            {
                if (item.Id == id)
                {
                    itemToDelete = item;
                    break;
                }
            }

            if (itemToDelete == null)
            {
                return false;
            }

            _records.Remove(itemToDelete);
            _storageService.SaveRecords(_records);
            return true;
        }

        public List<TrackerItem> FilterByCategory(string category)
        {
            return _records
                .Where(item => item.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public decimal CalculateTotalExpenses()
        {
            return _records
                .Where(item => item.Type.Equals("Expense", StringComparison.OrdinalIgnoreCase))
                .Sum(item => item.Amount);
        }

        public List<TrackerItem> SortByDate(bool ascending)
        {
            if (ascending)
            {
                return _records.OrderBy(item => item.Date).ToList();
            }

            return _records.OrderByDescending(item => item.Date).ToList();
        }

        public List<TrackerItem> SortByAmount(bool ascending)
        {
            if (ascending)
            {
                return _records.OrderBy(item => item.Amount).ToList();
            }

            return _records.OrderByDescending(item => item.Amount).ToList();
        }

        public List<string> GetCategories()
        {
            List<string> categories = new List<string>();

            foreach (TrackerItem item in _records)
            {
                bool alreadyExists = false;
                foreach (string existingCategory in categories)
                {
                    if (existingCategory.Equals(item.Category, StringComparison.OrdinalIgnoreCase))
                    {
                        alreadyExists = true;
                        break;
                    }
                }

                if (!alreadyExists && !string.IsNullOrWhiteSpace(item.Category))
                {
                    categories.Add(item.Category);
                }
            }

            return categories;
        }

        public void SaveAll()
        {
            _storageService.SaveRecords(_records);
        }

        public TrackerItem GetRecordById(int id)
        {
            TrackerItem? item = _storageService.GetTrackerItem(x => x.Id == id);
            if (item == null)
            {
                throw new RecordNotFoundException(id);
            }

            return item;
        }

        private int GenerateNextId()
        {
            // Find the highest existing ID and add 1 so deleting earlier records never causes duplicate IDs.
            int maxId = 0;

            foreach (TrackerItem item in _records)
            {
                if (item.Id > maxId)
                {
                    maxId = item.Id;
                }
            }

            return maxId + 1;
        }
    }
}