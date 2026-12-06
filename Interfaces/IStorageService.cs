using PersonalTracker.Models;

namespace PersonalTracker.Interfaces
{
    public interface IStorageService
    {
        void SaveRecords(List<TrackerItem> records);
        List<TrackerItem> LoadRecords();
        TrackerItem? GetTrackerItem(int id);
    }
}