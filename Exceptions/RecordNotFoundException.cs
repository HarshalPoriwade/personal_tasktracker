namespace PersonalTracker.Exceptions
{
    public class RecordNotFoundException : Exception
    {
        public int RecordId { get; }

        public RecordNotFoundException(int recordId)
            : base($"No record found with ID {recordId}.")
        {
            RecordId = recordId;
        }
    }
}
