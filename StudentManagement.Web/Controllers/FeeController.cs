using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Web.Services;
using StudentManagement.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using StudentManagement.Web.Constants;

namespace StudentManagement.Web.Controllers;

public class FeeController : Controller
{
    private readonly IFeeService _feeService;

    public FeeController(IFeeService feeService)
    {
        _feeService = feeService;
    }

    public async Task<IActionResult> Index(string? search, string? status)
    {
        var model = await _feeService.GetFeeListAsync(search, status);
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var model = await _feeService.GetStudentFeeDetailsAsync(id);
        if (model == null) return NotFound();
        return View(model);
    }

    public async Task<IActionResult> AddPayment(int id)
    {
        var model = await _feeService.GetPaymentFormAsync(id);
        if (model == null) return NotFound();

        if (model.Pending <= 0)
        {
            TempData["ErrorMessage"] = "This student has no pending fees.";
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddPayment(
        [Bind("StudentId,Amount,PaymentDate,Method,Notes")] PaymentCreateViewModel model)
    {
        if (!await _feeService.FillPaymentSummaryAsync(model)) return NotFound();

        if (model.PaymentDate.Date > DateTime.Today)
            ModelState.AddModelError(nameof(model.PaymentDate), "Payment date cannot be in the future.");

        if (!ModelState.IsValid) return View(model);

        try
        {
            var (success, error) = await _feeService.AddPaymentAsync(model);
            if (!success)
            {
                ModelState.AddModelError(nameof(model.Amount), error ?? "Could not record the payment.");
                return View(model);
            }
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Could not save the payment. Please try again.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Payment recorded successfully!";
        return RedirectToAction(nameof(Details), new { id = model.StudentId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DeletePayment(int paymentId)
    {
        int? studentId = await _feeService.DeletePaymentAsync(paymentId);
        if (studentId == null) return NotFound();

        TempData["SuccessMessage"] = "Payment deleted.";
        return RedirectToAction(nameof(Details), new { id = studentId });
    }
}