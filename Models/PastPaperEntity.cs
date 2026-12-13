using Azure;
using Azure.Data.Tables;

namespace ApolloSecondaryStudentPortal.Models
{
    // Mirrors exactly what the staff portal writes to Table Storage.
    // PartitionKey = "PastPaper", RowKey = the record's numeric ID as a string.
    public class PastPaperEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "PastPaper";
        public string RowKey { get; set; } = string.Empty;
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? Description { get; set; }
        public string? FilePath { get; set; }
        public string? FileName { get; set; }
        public DateTime UploadedDate { get; set; }
        public string? UploadedByName { get; set; }
    }
}