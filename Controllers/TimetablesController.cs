using ApolloSecondaryStudentPortal.Models.ViewModels;
using ApolloSecondaryStudentPortal.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApolloSecondaryStudentPortal.Controllers
{
    public class TimetablesController(
        IStudentTimetablesService service,
        ILogger<TimetablesController> logger) : Controller
    {
        // GET /Timetables
        [HttpGet]
        public async Task<IActionResult> Index(string? grade, int? year, string? term)
        {
            var filterVm = await service.GetFilterOptionsAsync();
            filterVm.Grade = grade;
            filterVm.Year = year;
            filterVm.Term = term;
            filterVm.Results = await service.GetFilteredAsync(grade, year, term);

            return View(filterVm);
        }

        // GET /Timetables/Download?rowKey=5
        [HttpGet]
        public async Task<IActionResult> Download(string rowKey)
        {
            try
            {
                var url = await service.GetDownloadUrlAsync(rowKey);

                if (string.IsNullOrWhiteSpace(url))
                {
                    TempData["Error"] = "This timetable does not have an attached file.";
                    return RedirectToAction(nameof(Index));
                }

                return Redirect(url);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error generating download URL for timetable {RowKey}", rowKey);
                TempData["Error"] = "Unable to generate a download link. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}