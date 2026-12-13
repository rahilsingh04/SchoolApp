using ApolloSecondaryStudentPortal.Models.ViewModels;

namespace ApolloSecondaryStudentPortal.Services
{
    public interface IStudentPastPapersService
    {
        Task<PastPaperFilterViewModel> GetFilterOptionsAsync();
        Task<List<PastPaperViewModel>> GetFilteredAsync(string? grade, string? subject, int? year);
        Task<string?> GetDownloadUrlAsync(string rowKey);
    }
}