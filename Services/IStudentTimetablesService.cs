using ApolloSecondaryStudentPortal.Models.ViewModels;

namespace ApolloSecondaryStudentPortal.Services
{
    public interface IStudentTimetablesService
    {
        Task<TimetableFilterViewModel> GetFilterOptionsAsync();
        Task<List<TimetableViewModel>> GetFilteredAsync(string? grade, int? year, string? term);
        Task<string?> GetDownloadUrlAsync(string rowKey);
    }
}