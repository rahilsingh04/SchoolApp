using ApolloSecondaryStudentPortal.Models.ViewModels;
using ApolloSecondaryStudentPortal.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApolloSecondaryStudentPortal.Controllers
{


    public class PastPapersController(


        IStudentPastPapersService service,
        ILogger<PastPapersController> logger) : Controller
    {
        // GET /PastPapers
        [HttpGet]
        public async Task<IActionResult> Index(string? grade, string? subject, int? year)
        {
            var filterVm = await service.GetFilterOptionsAsync();
            filterVm.Grade = grade;
            filterVm.Subject = subject;
            filterVm.Year = year;
            filterVm.Results = await service.GetFilteredAsync(grade, subject, year);

            return View(filterVm);
        }

        // GET /PastPapers/Download?rowKey=8
        [HttpGet]
        public async Task<IActionResult> Download(string rowKey)
        {
            try
            {
                var url = await service.GetDownloadUrlAsync(rowKey);

                if (string.IsNullOrWhiteSpace(url))
                {
                    TempData["Error"] = "This paper does not have an attached file.";
                    return RedirectToAction(nameof(Index));
                }

                return Redirect(url);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error generating download URL for rowKey {RowKey}", rowKey);
                TempData["Error"] = "Unable to generate a download link. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}