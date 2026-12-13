using ApolloSecondaryStudentPortal.Models.ViewModels;
using ApolloSecondaryStudentPortal.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApolloSecondaryStudentPortal.Controllers
{
    public class NoticesController(
        IStudentNoticesService service,
        ILogger<NoticesController> logger) : Controller
    {
        // GET /Notices
        [HttpGet]
        public async Task<IActionResult> Index(
            string? category, string? importance, string? sort)
        {
            var filterVm = await service.GetFilterOptionsAsync();
            filterVm.Category = category;
            filterVm.Importance = importance;
            filterVm.Sort = sort;
            filterVm.Results = await service.GetFilteredAsync(category, importance, sort);

            return View(filterVm);
        }

        // GET /Notices/Detail/5
        [HttpGet]
        public async Task<IActionResult> Detail(string rowKey)
        {
            var notice = await service.GetByRowKeyAsync(rowKey);
            if (notice == null) return NotFound();
            return View(notice);
        }

        // GET /Notices/Download?rowKey=5
        [HttpGet]
        public async Task<IActionResult> Download(string rowKey)
        {
            try
            {
                var url = await service.GetAttachmentUrlAsync(rowKey);
                if (string.IsNullOrWhiteSpace(url))
                {
                    TempData["Error"] = "This notice does not have an attachment.";
                    return RedirectToAction(nameof(Index));
                }
                return Redirect(url);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error generating attachment URL for notice {RowKey}", rowKey);
                TempData["Error"] = "Unable to generate download link. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}