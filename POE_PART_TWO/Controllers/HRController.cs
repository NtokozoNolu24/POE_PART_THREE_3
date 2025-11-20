using ClosedXML.Excel;   // We'll add this NuGet package
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POE_PART_TWO.Data;
using POE_PART_TWO.Models;

[Authorize(Roles = "HR")]
public class HRController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<AppUser> _userManager;

    public HRController(AppDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        ViewBag.HRName = user?.Email ?? "HR Admin";

        var approvedClaims = await _context.LecturerClaims
            .Where(c => c.Status == "Approved")
            .OrderByDescending(c => c.SubmissionDate)
            .ToListAsync();

        return View(approvedClaims);
    }

    // GENERATE EXCEL REPORT FOR PAYMENT
    public async Task<IActionResult> GeneratePaymentReport()
    {
        var approvedClaims = await _context.LecturerClaims
            .Where(c => c.Status == "Approved")
            .OrderBy(c => c.Username)
            .ToListAsync();

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Payment Report");

        // Header
        worksheet.Cell(1, 1).Value = "LECTURER PAYMENT REPORT";
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 16;
        worksheet.Cell(1, 1).Style.Fill.BackgroundColor = XLColor.FromArgb(75, 0, 130); // Indigo
        worksheet.Cell(1, 1).Style.Font.FontColor = XLColor.White;

        // Table Headers
        var headerRow = worksheet.Row(3);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.FromArgb(106, 13, 173);
        headerRow.Style.Font.FontColor = XLColor.White;

        worksheet.Cell(3, 1).Value = "Lecturer";
        worksheet.Cell(3, 2).Value = "Faculty";
        worksheet.Cell(3, 3).Value = "Hours";
        worksheet.Cell(3, 4).Value = "Rate";
        worksheet.Cell(3, 5).Value = "Total Amount";
        worksheet.Cell(3, 6).Value = "Submitted";

        // Data
        int row = 4;
        decimal grandTotal = 0;
        foreach (var c in approvedClaims)
        {
            worksheet.Cell(row, 1).Value = c.Username;
            worksheet.Cell(row, 2).Value = c.FacultyName;
            worksheet.Cell(row, 3).Value = c.HoursWorked;
            worksheet.Cell(row, 4).Value = c.HourlyRate;
            worksheet.Cell(row, 5).Value = c.TotalAmount;
            worksheet.Cell(row, 6).Value = c.SubmissionDate.ToString("yyyy-MM-dd");
            grandTotal += (decimal)c.TotalAmount;
            row++;
        }

        // Grand Total
        worksheet.Cell(row + 1, 4).Value = "GRAND TOTAL:";
        worksheet.Cell(row + 1, 5).Value = grandTotal;
        worksheet.Cell(row + 1, 4).Style.Font.Bold = true;
        worksheet.Cell(row + 1, 5).Style.Font.Bold = true;
        worksheet.Cell(row + 1, 5).Style.Fill.BackgroundColor = XLColor.Yellow;

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;

        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Payment_Report_{DateTime.Now:yyyyMMdd}.xlsx");
    }
}