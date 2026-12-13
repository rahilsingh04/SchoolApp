namespace ApolloSecondaryStudentPortal.Models.ViewModels
{
    public class PastPaperViewModel
    {
        public string RowKey { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty;
        public int Year { get; set; }
        public string? Description { get; set; }
        public string? FileName { get; set; }
        public DateTime UploadedDate { get; set; }
    }

    public class PastPaperFilterViewModel
    {
        public string? Grade { get; set; }
        public string? Subject { get; set; }
        public int? Year { get; set; }

        public List<PastPaperViewModel> Results { get; set; } = [];
        public List<string> AvailableGrades { get; set; } = [];
        public List<string> AvailableSubjects { get; set; } = [];
        public List<int> AvailableYears { get; set; } = [];
    }
}