using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POE_PART_TWO.Data;
using POE_PART_TWO.Models;

[Authorize(Roles = "Programme Coordinator/Manager")]
public class CoordinatorController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public CoordinatorController(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // MAIN DASHBOARD – ALL PENDING CLAIMS
    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        ViewBag.CoordinatorName = user?.Email ?? "Coordinator";

        var pendingClaims = await _context.LecturerClaims
            .Where(c => c.Status == "Pending")
            .OrderByDescending(c => c.SubmissionDate)
            .ToListAsync();

        return View(pendingClaims);
    }

    // APPROVE CLAIM
    [HttpPost]
    public async Task<IActionResult> Approve(int id, string notes = "")
    {
        var claim = await _context.LecturerClaims.FindAsync(id);
        if (claim == null) return NotFound();

        claim.Status = "Approved";
        claim.AdditionalNotes = string.IsNullOrWhiteSpace(notes) ? "Approved by Coordinator" : notes;
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Claim #{id} approved successfully!";
        return RedirectToAction("Dashboard");
    }

    // REJECT CLAIM WITH REASON
    [HttpPost]
    public async Task<IActionResult> Reject(int id, string notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
        {
            TempData["Error"] = "You must provide a reason for rejection.";
            return RedirectToAction("Dashboard");
        }

        var claim = await _context.LecturerClaims.FindAsync(id);
        if (claim == null) return NotFound();

        claim.Status = "Rejected";
        claim.AdditionalNotes = "REJECTED: " + notes;
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Claim #{id} rejected.";
        return RedirectToAction("Dashboard");
    }

    // DOWNLOAD FILE (reuse from LecturerClaims if you want, or add here)
    public async Task<IActionResult> Download(int id)
    {
        var claim = await _context.LecturerClaims.FindAsync(id);
        if (claim?.ClaimFile == null) return NotFound();

        return File(claim.ClaimFile, "application/octet-stream", $"Claim_{id}_SupportingDocument.pdf");
    }
}