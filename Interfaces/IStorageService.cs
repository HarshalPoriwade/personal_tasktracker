namespace PersonalTracker.Interfaces
{
    public interface IStorageService<T>
    {
        void SaveRecords(List<T> records);
        List<T> LoadRecords();
        T? GetTrackerItem(Func<T, bool> predicate);
    }
}