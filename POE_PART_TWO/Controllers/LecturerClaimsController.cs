using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POE_PART_TWO.Data;
using POE_PART_TWO.Models;
using System.IO;

[Authorize(Roles = "Lecturer")]
public class LecturerClaimsController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;

    public LecturerClaimsController(AppDbContext context,
                                     UserManager<AppUser> userManager,
                                     SignInManager<AppUser> signInManager)
    {
        _context = context;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // MAIN DASHBOARD - shows only THEIR claims
    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user != null)
        {
            ViewBag.WelcomeMessage = $"Welcome back, {user.Email}!";
        }
        else
        {
            ViewBag.WelcomeMessage = "Welcome back!";
        }

        return View();
    }

    // SUBMIT CLAIM - GET
    public IActionResult Create()
    {
        return View();
    }

    // SUBMIT CLAIM - POST
    // POST: Submit Claim (THIS ONE WORKS 100%)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LecturerClaim model, IFormFile? ClaimFile)
    {
        // Remove the claim from ModelState so validation doesn't block us
        ModelState.Remove("ClaimId");
        ModelState.Remove("SubmissionDate");
        ModelState.Remove("Status");
        ModelState.Remove("UserId");
        ModelState.Remove("Username");

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Auto-calculate total
        model.TotalAmount = model.HoursWorked * model.HourlyRate;

        // File upload
        if (ClaimFile != null && ClaimFile.Length > 0)
        {
            if (ClaimFile.Length > 5 * 1024 * 1024) // 5MB
            {
                ModelState.AddModelError("ClaimFile", "File too large (max 5MB)");
                return View(model);
            }

            using var stream = new MemoryStream();
            await ClaimFile.CopyToAsync(stream);
            model.ClaimFile = stream.ToArray();
        }

        // Set required fields
        model.UserId = user.Id;
        model.Username = user.Email ?? user.UserName;
        model.SubmissionDate = DateTime.Now;
        model.Status = "Pending";

        _context.LecturerClaims.Add(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Claim submitted successfully! You can track it now.";
        return RedirectToAction("TrackLecturerClaims"); // or Dashboard
    }
    public async Task<IActionResult> Download(int id)
    {
        var claim = await _context.LecturerClaims.FindAsync(id);
        if (claim == null || claim.ClaimFile == null || claim.UserId != _userManager.GetUserId(User))
            return NotFound();

        return File(claim.ClaimFile, "application/octet-stream", "supporting-document.pdf");
    }

    // LECTURER-ONLY: Track my own claims
    public async Task<IActionResult> TrackLecturerClaims()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login", "Account");

        var myClaims = await _context.LecturerClaims
            .Where(c => c.UserId == user.Id)
            .OrderByDescending(c => c.SubmissionDate)
            .ToListAsync();

        return View(myClaims);
    }

    // EDIT CLAIM - GET
    public async Task<IActionResult> Edit(int id)
    {
        var claim = await _context.LecturerClaims.FindAsync(id);
        if (claim == null || claim.UserId != _userManager.GetUserId(User) || claim.Status != "Pending")
            return Forbid(); // or Redirect with error

        return View(claim);
    }

    // EDIT CLAIM - POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LecturerClaim model, IFormFile? ClaimFile)
    {
        if (id != model.ClaimId) return NotFound();

        var existing = await _context.LecturerClaims.FindAsync(id);
        if (existing == null || existing.UserId != _userManager.GetUserId(User) || existing.Status != "Pending")
            return Forbid();

        if (ModelState.IsValid)
        {
            // Update fields
            existing.FacultyName = model.FacultyName;
            existing.SessionsCovered = model.SessionsCovered;
            existing.HoursWorked = model.HoursWorked;
            existing.HourlyRate = model.HourlyRate;
            existing.TotalAmount = model.HoursWorked * model.HourlyRate;
            existing.AdditionalNotes = model.AdditionalNotes;

            // Replace file if new one uploaded
            if (ClaimFile != null && ClaimFile.Length > 0)
            {
                using var stream = new MemoryStream();
                await ClaimFile.CopyToAsync(stream);
                existing.ClaimFile = stream.ToArray();
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Claim updated successfully!";
            return RedirectToAction("TrackLecturerClaims");
        }

        return View(model);
    }

    // DELETE CLAIM
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var claim = await _context.LecturerClaims.FindAsync(id);
        if (claim == null || claim.UserId != _userManager.GetUserId(User) || claim.Status != "Pending")
            return Forbid();

        _context.LecturerClaims.Remove(claim);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Claim deleted successfully.";
        return RedirectToAction("TrackLecturerClaims");
    }

    // LOGOUT
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login", "Account");
    }
}