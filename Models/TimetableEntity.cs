using Azure;
using Azure.Data.Tables;

namespace ApolloSecondaryStudentPortal.Models
{
    public class TimetableEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "Timetable";
        public string RowKey { get; set; } = string.Empty;
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public string Grade { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Term { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? FilePath { get; set; }
        public string? FileName { get; set; }
        public DateTime UploadedDate { get; set; }
        public string? UploadedByName { get; set; }
    }
}