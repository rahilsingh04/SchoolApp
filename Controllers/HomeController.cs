using ApolloStudentPortal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;

namespace ApolloStudentPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _configuration;

        public HomeController(ILogger<HomeController> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return Redirect("~/school/index.html");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult NotificationPreferences()
        {
            var config = _configuration.GetSection("Firebase");
            ViewBag.VapidKey = config["VapidKey"] ?? "";
            ViewBag.FirebaseApiKey = config["ApiKey"] ?? "";
            ViewBag.FirebaseAuthDomain = config["AuthDomain"] ?? "";
            ViewBag.FirebaseProjectId = config["ProjectId"] ?? "";
            ViewBag.FirebaseStorageBucket = config["StorageBucket"] ?? "";
            ViewBag.FirebaseMessagingSenderId = config["MessagingSenderId"] ?? "";
            ViewBag.FirebaseAppId = config["AppId"] ?? "";

            // pass the Staff Portal base URL
            ViewBag.StaffPortalBaseUrl = _configuration["StaffPortal:BaseUrl"] ?? "https://localhost:7256";

            return View();
        }
    }
}