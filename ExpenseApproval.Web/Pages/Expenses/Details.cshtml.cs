using ExpenseApproval.Web.Data;
using ExpenseApproval.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ExpenseApproval.Web.Pages.Expenses;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public DetailsModel(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public ExpenseRequest Expense { get; private set; } = null!;

    public bool CanEditDraft { get; private set; }

    public bool CanSubmitDraft { get; private set; }

    public bool CanDecide { get; private set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var userId = _userManager.GetUserId(User);
        var expense = await _db.ExpenseRequests
            .AsNoTracking()
            .Include(e => e.Owner)
            .Include(e => e.Approver)
            .SingleOrDefaultAsync(e => e.Id == id);
        if (expense == null)
        {
            return NotFound();
        }

        if (expense.Status == ExpenseStatus.Draft && !expense.IsOwner(userId))
        {
            return Forbid();
        }

        Expense = expense;
        CanEditDraft = expense.CanEditDraft(userId);
        CanSubmitDraft = expense.CanSubmit(userId);
        CanDecide = expense.CanDecide(userId);

        return Page();
    }

    public async Task<IActionResult> OnPostSubmitAsync(Guid id)
    {
        var userId = _userManager.GetUserId(User);
        var expense = await _db.ExpenseRequests.SingleOrDefaultAsync(e => e.Id == id);
        if (expense == null)
        {
            return NotFound();
        }

        if (!expense.CanSubmit(userId))
        {
            return Forbid();
        }

        expense.Status = ExpenseStatus.Submitted;
        expense.SubmittedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostApproveAsync(Guid id)
    {
        return await DecideAsync(id, ExpenseStatus.Approved);
    }

    public async Task<IActionResult> OnPostRejectAsync(Guid id)
    {
        return await DecideAsync(id, ExpenseStatus.Rejected);
    }

    private async Task<IActionResult> DecideAsync(Guid id, ExpenseStatus decision)
    {
        var userId = _userManager.GetUserId(User);
        var expense = await _db.ExpenseRequests.SingleOrDefaultAsync(e => e.Id == id);
        if (expense == null)
        {
            return NotFound();
        }

        if (expense.IsOwner(userId))
        {
            return Forbid();
        }

        if (expense.Status != ExpenseStatus.Submitted)
        {
            return Forbid();
        }

        expense.Status = decision;
        expense.DecidedAt = DateTime.UtcNow;
        expense.ApproverUserId = userId;
        await _db.SaveChangesAsync();

        return RedirectToPage(new { id });
    }
}
