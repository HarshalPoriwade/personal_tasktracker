# Personal Expense & Task Tracker
 
A C# console application for managing daily tasks and tracking expenses with category tagging, search, filtering, sorting, and automatic JSON file persistence.
 
---
 
## Features
 
- **Add Records:** Create **Tasks** (with cost automatically set to `0`) or **Expenses** with a title, category, amount, and date.
- **View All Records:** Display all stored tasks and expenses in a clean, formatted console table.
- **Get Record by ID:** Look up and display a specific task or expense using its unique ID.
- **Search Records:** Perform case-insensitive keyword searches across record titles and categories.
- **Filter by Category:** View available categories and filter records by a chosen category.
- **Calculate Total Expenses:** Automatically sum the amounts of all expense records (excluding tasks).
- **Sort Records:** Sort records in ascending or descending order by **Date** or **Amount**.
- **Delete Records:** Remove records by ID with immediate persistence and non-repeating ID generation.
- **Automatic JSON Persistence:** Automatically saves updates to `records.json` and reloads existing records on application startup.
- **Input Validation:** Handles invalid menu choices, empty text, negative/non-numeric amounts, malformed dates, and missing or blank JSON files without crashing.
 
---
 
## Project Structure
 
```text
PersonalTracker/
├── Interfaces/
│   └── IStorageService.cs      # Storage contract for saving, loading, and retrieving records
├── Models/
│   └── TrackerItem.cs          # Data model representing a Task or Expense
├── Services/
│   ├── JsonStorageService.cs   # JSON file serialization and deserialization using System.Text.Json
│   └── TrackerService.cs       # Core business logic (CRUD, search, filter, sort, total calculation)
├── Program.cs                  # Console menu UI and input validation helpers
└── PersonalTracker.csproj      # .NET project configuration