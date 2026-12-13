namespace ApolloSecondaryStudentPortal.Models.ViewModels
{
    public class NoticeViewModel
    {
        public string RowKey { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? Category { get; set; }
        public bool IsImportant { get; set; }
        public string? FileName { get; set; }
        public DateTime PublishedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool HasAttachment => !string.IsNullOrWhiteSpace(FileName);
    }

    public class NoticeFilterViewModel
    {
        public string? Category { get; set; }
        public string? Importance { get; set; } // "all", "important", "normal"
        public string? Sort { get; set; }        // "latest", "oldest"

        public List<NoticeViewModel> Results { get; set; } = [];
        public List<string> AvailableCategories { get; set; } = [];
    }
}