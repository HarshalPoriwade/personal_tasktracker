using PersonalTracker.Exceptions;
using PersonalTracker.Interfaces;
using PersonalTracker.Models;
using PersonalTracker.Services;

namespace PersonalTracker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IStorageService<TrackerItem> storageService = new JsonStorageService<TrackerItem>("records.json");
            TrackerService trackerService = new TrackerService(storageService);

            RunMenu(trackerService);
        }

        private static void RunMenu(TrackerService trackerService)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("   Personal Expense & Task Tracker");
            Console.WriteLine("==========================================");

            List<TrackerItem> existingRecords = trackerService.ViewRecords();
            Console.WriteLine("Loaded " + existingRecords.Count + " record(s) from records.json.");

            bool keepRunning = true;

            while (keepRunning)
            {
                try
                {
                    DisplayMenu();
                    Console.Write("Choose an option (1-9): ");
                    string? choice = Console.ReadLine();

                    if (choice == null)
                    {
                        break;
                    }

                    choice = choice.Trim();

                    if (choice == "1")
                    {
                        HandleAddRecord(trackerService);
                    }
                    else if (choice == "2")
                    {
                        HandleViewAllRecords(trackerService);
                    }
                    else if (choice == "3")
                    {
                        HandleSearchRecords(trackerService);
                    }
                    else if (choice == "4")
                    {
                        HandleFilterByCategory(trackerService);
                    }
                    else if (choice == "5")
                    {
                        HandleCalculateTotalExpenses(trackerService);
                    }
                    else if (choice == "6")
                    {
                        HandleSortRecords(trackerService);
                    }
                    else if (choice == "7")
                    {
                        HandleDeleteRecord(trackerService);
                    }
                    else if (choice == "8")
                    {
                        trackerService.SaveAll();
                        Console.WriteLine("Records saved. Goodbye!");
                        keepRunning = false;
                    }
                    else if (choice == "9")
                    {
                        HandleGetById(trackerService);
                    }
                    else
                    {
                        Console.WriteLine("Invalid option. Please enter a number between 1 and 9.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An unexpected error occurred: " + ex.Message);
                }
            }
        }

        private static void DisplayMenu()
        {
            Console.WriteLine();
            Console.WriteLine("------------------ MENU ------------------");
            Console.WriteLine("1. Add Task or Expense");
            Console.WriteLine("2. View All Records");
            Console.WriteLine("3. Search Records");
            Console.WriteLine("4. Filter Records by Category");
            Console.WriteLine("5. View Total Expenses");
            Console.WriteLine("6. Sort Records (by Date or Amount)");
            Console.WriteLine("7. Delete Record");
            Console.WriteLine("8. Save and Exit");
            Console.WriteLine("9. Get ID");
            Console.WriteLine("------------------------------------------");
        }

        private static void HandleAddRecord(TrackerService trackerService)
        {
            Console.WriteLine();
            Console.WriteLine("--- Add New Record ---");
            string type = ReadRecordType();
            string title = ReadNonEmptyString("Enter Title: ");
            string category = ReadNonEmptyString("Enter Category (e.g., Work, Food, Bills, Personal): ");

            decimal amount = 0;
            if (type == "Expense")
            {
                amount = ReadPositiveDecimal("Enter Expense Amount: ");
            }

            DateTime date = ReadDate("Enter Date (yyyy-MM-dd) or press Enter for today: ");

            TrackerItem addedItem = trackerService.AddRecord(type, title, category, amount, date);
            Console.WriteLine("Record added and saved successfully with ID " + addedItem.Id + ".");
        }

        private static void HandleViewAllRecords(TrackerService trackerService)
        {
            Console.WriteLine();
            Console.WriteLine("--- All Records ---");
            List<TrackerItem> records = trackerService.ViewRecords();
            PrintRecords(records);
        }

        private static void HandleSearchRecords(TrackerService trackerService)
        {
            Console.WriteLine();
            Console.WriteLine("--- Search Records ---");
            string keyword = ReadNonEmptyString("Enter keyword to search (Title or Category): ");
            List<TrackerItem> matches = trackerService.SearchRecords(keyword);
            PrintRecords(matches);
        }

        private static void HandleFilterByCategory(TrackerService trackerService)
        {
            Console.WriteLine();
            Console.WriteLine("--- Filter by Category ---");

            List<string> categories = trackerService.GetCategories();
            if (categories.Count == 0)
            {
                Console.WriteLine("No records available to filter.");
                return;
            }

            Console.WriteLine("Available categories: " + string.Join(", ", categories));
            string selectedCategory = ReadNonEmptyString("Enter Category to filter by: ");

            List<TrackerItem> filtered = trackerService.FilterByCategory(selectedCategory);
            PrintRecords(filtered);
        }

        private static void HandleCalculateTotalExpenses(TrackerService trackerService)
        {
            Console.WriteLine();
            Console.WriteLine("--- Total Expenses ---");
            decimal total = trackerService.CalculateTotalExpenses();
            Console.WriteLine("Total Expenses: " + total.ToString("0.00"));
        }

        private static void HandleSortRecords(TrackerService trackerService)
        {
            Console.WriteLine();
            Console.WriteLine("--- Sort Records ---");
            Console.WriteLine("1. Sort by Date");
            Console.WriteLine("2. Sort by Amount");
            int sortField = ReadMenuChoice("Choose sort option (1 or 2): ", 1, 2);

            Console.WriteLine("1. Ascending (oldest/lowest first)");
            Console.WriteLine("2. Descending (newest/highest first)");
            int sortOrder = ReadMenuChoice("Choose sort order (1 or 2): ", 1, 2);

            bool ascending = sortOrder == 1;
            List<TrackerItem> sortedRecords;

            if (sortField == 1)
            {
                sortedRecords = trackerService.SortByDate(ascending);
            }
            else
            {
                sortedRecords = trackerService.SortByAmount(ascending);
            }

            PrintRecords(sortedRecords);
        }

        private static void HandleDeleteRecord(TrackerService trackerService)
        {
            Console.WriteLine();
            Console.WriteLine("--- Delete Record ---");
            List<TrackerItem> records = trackerService.ViewRecords();

            if (records.Count == 0)
            {
                Console.WriteLine("There are no records to delete.");
                return;
            }

            PrintRecords(records);
            int idToDelete = ReadInt("Enter the ID of the record to delete: ");
            bool deleted = trackerService.DeleteRecord(idToDelete);

            if (deleted)
            {
                Console.WriteLine("Record with ID " + idToDelete + " was deleted and changes were saved.");
            }
            else
            {
                Console.WriteLine("No record found with ID " + idToDelete + ".");
            }
        }

        private static void HandleGetById(TrackerService trackerService)
        {
            Console.WriteLine();
            Console.WriteLine("--- Get Record by ID ---");
            int id = 2;

            try
            {
                TrackerItem item = trackerService.GetRecordById(id);
                PrintRecords(new List<TrackerItem> { item });
            }
            catch (RecordNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Lookup completed.");
            }
        }

        private static void PrintRecords(List<TrackerItem> records)
        {
            if (records.Count == 0)
            {
                Console.WriteLine("No matching records found.");
                return;
            }

            Console.WriteLine("ID | Type    | Date       | Category        | Amount     | Title");
            Console.WriteLine("--------------------------------------------------------------------------");

            foreach (TrackerItem item in records)
            {
                string amountDisplay;
                if (item.Type == "Task")
                {
                    amountDisplay = "-";
                }
                else
                {
                    amountDisplay = item.Amount.ToString("0.00");
                }

                Console.WriteLine(
                    item.Id.ToString().PadRight(2) + " | " +
                    item.Type.PadRight(7) + " | " +
                    item.Date.ToString("yyyy-MM-dd") + " | " +
                    item.Category.PadRight(15) + " | " +
                    amountDisplay.PadRight(10) + " | " +
                    item.Title);
            }
        }

        private static string ReadRecordType()
        {
            while (true)
            {
                Console.WriteLine("Select Record Type:");
                Console.WriteLine("1. Task");
                Console.WriteLine("2. Expense");
                Console.Write("Enter 1 or 2: ");

                string? input = Console.ReadLine();
                if (input == null)
                {
                    throw new InvalidOperationException("Input stream ended unexpectedly.");
                }

                input = input.Trim();

                if (input == "1")
                {
                    return "Task";
                }
                else if (input == "2")
                {
                    return "Expense";
                }

                Console.WriteLine("Invalid choice. Please enter 1 for Task or 2 for Expense.");
            }
        }

        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new InvalidOperationException("Input stream ended unexpectedly.");
                }

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        private static decimal ReadPositiveDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new InvalidOperationException("Input stream ended unexpectedly.");
                }

                if (decimal.TryParse(input.Trim(), out decimal value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Invalid amount. Please enter a valid number greater than 0.");
            }
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new InvalidOperationException("Input stream ended unexpectedly.");
                }

                if (int.TryParse(input.Trim(), out int value))
                {
                    return value;
                }

                Console.WriteLine("Invalid number. Please enter a whole number.");
            }
        }

        private static int ReadMenuChoice(string prompt, int min, int max)
        {
            while (true)
            {
                int value = ReadInt(prompt);
                if (value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine("Please enter a number between " + min + " and " + max + ".");
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new InvalidOperationException("Input stream ended unexpectedly.");
                }

                if (string.IsNullOrWhiteSpace(input))
                {
                    return DateTime.Today;
                }

                if (DateTime.TryParse(input.Trim(), out DateTime parsedDate))
                {
                    return parsedDate.Date;
                }

                Console.WriteLine("Invalid date format. Please use yyyy-MM-dd (for example, 2026-11-28).");
            }
        }
    }
}