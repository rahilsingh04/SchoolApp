namespace ApolloSecondaryStudentPortal.Models.ViewModels
{
    public class TimetableViewModel
    {
        public string RowKey { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Term { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? FileName { get; set; }
        public DateTime UploadedDate { get; set; }
        public bool HasFile => !string.IsNullOrWhiteSpace(FileName);
    }

    public class TimetableFilterViewModel
    {
        public string? Grade { get; set; }
        public int? Year { get; set; }
        public string? Term { get; set; }

        public List<TimetableViewModel> Results { get; set; } = [];
        public List<string> AvailableGrades { get; set; } = [];
        public List<int> AvailableYears { get; set; } = [];
        public List<string> AvailableTerms { get; set; } = [];
    }
}