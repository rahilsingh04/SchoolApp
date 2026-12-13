using Azure;
using Azure.Data.Tables;

namespace ApolloSecondaryStudentPortal.Models
{
    // Mirrors exactly what the staff portal writes to Table Storage.
    // PartitionKey = "Notice", RowKey = the record's numeric ID as a string.
    public class NoticeEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "Notice";
        public string RowKey { get; set; } = string.Empty;
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? Category { get; set; }
        public bool IsImportant { get; set; }
        public string? FilePath { get; set; }
        public string? FileName { get; set; }
        public DateTime PublishedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public string? UploadedByName { get; set; }
    }
}