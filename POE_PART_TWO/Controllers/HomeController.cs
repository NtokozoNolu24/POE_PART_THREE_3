using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using POE_PART_TWO.Models;
using POE_PART_TWO.Data;

namespace POE_PART_TWO.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;
        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }


        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Register(string name, string email, string loginPassword)
        {
            return View();
        }

        public IActionResult Claims(string FacultyName, string ModuleName, string Sessions,
                                    string Hours, string UploadFile, string Rate, string TotalAmount)
        {
            return View();
        }

        public IActionResult Dashboard()
        {
            return View();
        }
        public IActionResult TrackClaim()
        {
            var claims = _context.LecturerClaims
                                 .ToList();
            return View(claims);
        }

        public IActionResult CoordinatorDashboard()
        {
            
            return RedirectToAction("VerifyClaims", "Claims");
        }
        public IActionResult PendingClaims()
        {
            var claims = _context.LecturerClaims.ToList();
            return View(claims);
        }

       /* public IActionResult Approved_Claims()
        {
            var approvedClaimsList = new List<LecturerClaim>
{
    new LecturerClaim { UserId = 1, Username = "Dr. Smith", FacultyName = "Engineering", Role = "Lecturer", SessionsCovered = "Week 1-2", HoursWorked = 10, TotalAmount = 1000, Status = "Approved", AdditionalNotes= "Hello" },
    new LecturerClaim { UserId = 2, Username = "Prof. Johnson", FacultyName = "Science", Role = "Programme Coordinator", SessionsCovered = "Week 3-4", HoursWorked = 15, TotalAmount = 1500, Status = "Approved", AdditionalNotes = "Hello" },
    new LecturerClaim { UserId = 3, Username = "Dr. Adams", FacultyName = "Arts", Role = "Lecturer", SessionsCovered = "Week 5", HoursWorked = 5, TotalAmount = 500, Status = "Approved", AdditionalNotes = "Hello" }
};

            return View(approvedClaimsList);
        }*/

        public IActionResult Pre_Approved_Claims()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
