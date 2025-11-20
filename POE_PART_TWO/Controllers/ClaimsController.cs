using Microsoft.AspNetCore.Mvc;
using POE_PART_TWO.Data; 
using POE_PART_TWO.Models; 
using System.IO;

/*public class ClaimsController : Controller
{
    private readonly AppDbContext _context;

    public ClaimsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Create Claim Form
    // GET
    public IActionResult Create()
    {
        return View("Create"); 
    }

    // POST: Create Claim
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Id,Username,FacultyName,Role,SessionsCovered,HoursWorked,TotalAmount,Status,AdditionalNotes")] LecturerClaim model, IFormFile ClaimFile)
    {
        if (ModelState.IsValid)
        {
            // Handle file upload if provided
            if (ClaimFile != null && ClaimFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = Path.GetFileName(ClaimFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ClaimFile.CopyTo(stream);
                }

            }

            // Capture submission timestamp
            //model.ApprovedDate = DateTime.Now;


            // Add claim to database
            _context.LecturerClaims.Add(model);
            _context.SaveChanges();

            // Redirect to TrackClaims page to show the new entry
            return RedirectToAction("Index");
        }

        // If validation fails, return form with errors
        return View(model);
    }

    public IActionResult Index()
    {
        var claims = _context.LecturerClaims
                             .OrderByDescending(c => c.UserId)
                             .ToList();
        return View("~/Views/Claims/Index.cshtml", claims);
    }


    public IActionResult TrackClaims()
    {
        var claims = _context.LecturerClaims.ToList();
        return View(claims);
    }

   /* public IActionResult VerifyClaims()
    {
        var Role = HttpContext.User.FindFirst("Role")?.Value;
        if (Role != "Coordinator" && Role != "Manager")
        {
            return Unauthorized(); 
        }

        var pendingClaims = _context.LecturerClaims.Where(c => c.Status == "Pending").ToList();
        return View(pendingClaims);
    }*/


/*[HttpPost]
public IActionResult ApproveClaim(int id)
{
    var claim = _context.LecturerClaims.Find(id);
    if (claim != null)
    {
        claim.Status = "Approved";
        //claim.ApprovedDate = DateTime.Now;
        _context.SaveChanges();
    }
    return RedirectToAction("VerifyClaims");
}*/

/* [HttpPost]
 public IActionResult RejectClaim(int id)
 {
     var claim = _context.LecturerClaims.Find(id);
     if (claim != null)
     {
         claim.Status = "Rejected";
         _context.SaveChanges();
     }
     return RedirectToAction("VerifyClaims");
 }

 public IActionResult CoordinatorDashboard()
 {
     var pendingClaims = _context.LecturerClaims
                                 .Where(c => c.Status == "Pending")
                                 .OrderByDescending(c => c.UserId)
                                 .ToList();
     return View(pendingClaims);
 }


 public IActionResult RejectClaims(int id)
 {
     var claim = _context.LecturerClaims.Find(id);
     if (claim != null)
     {
         claim.Status = ClaimStatus.Rejected.ToString();
         //claim.ApprovedDate = DateTime.Now;
         _context.SaveChanges();
     }
     return RedirectToAction("TrackClaims");
 }
}*/
