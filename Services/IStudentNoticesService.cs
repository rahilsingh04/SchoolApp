using ApolloSecondaryStudentPortal.Models.ViewModels;

namespace ApolloSecondaryStudentPortal.Services
{
    public interface IStudentNoticesService
    {
        Task<NoticeFilterViewModel> GetFilterOptionsAsync();
        Task<List<NoticeViewModel>> GetFilteredAsync(string? category, string? importance, string? sort);
        Task<string?> GetAttachmentUrlAsync(string rowKey);
        Task<NoticeViewModel?> GetByRowKeyAsync(string rowKey);
    }
}