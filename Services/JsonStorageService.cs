using System.Text.Json;
using PersonalTracker.Interfaces;

namespace PersonalTracker.Services
{
    // Saves and loads tracker records using a local JSON file.
    public class JsonStorageService<T> : IStorageService<T>
    {
        
        private readonly string _filePath;

        public JsonStorageService(string filePath = "records.json")
        {
            _filePath = filePath;
        }

        public void SaveRecords(List<T> records)
        {
            try
            {
                // Format the JSON with indentation so records.json is easy to read.
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(records, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving records to file: " + ex.Message);
            }
        }

        public List<T> LoadRecords()
        {
            try
            {
                // If records.json does not exist yet (first run), start with an empty list.
                if (!File.Exists(_filePath))
                {
                    return new List<T>();
                }

                string json = File.ReadAllText(_filePath);

                // If the file is blank, return an empty list instead of crashing.
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<T>();
                }

                List<T>? loadedRecords = JsonSerializer.Deserialize<List<T>>(json);

                if (loadedRecords == null)
                {
                    return new List<T>();
                }

                return loadedRecords;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading records from file: " + ex.Message);
                return new List<T>();
            }
        }

        public T? GetTrackerItem(Func<T, bool> predicate)
        {
            List<T> loadRecord = LoadRecords();
            return loadRecord.FirstOrDefault(predicate);
        }
    }
}