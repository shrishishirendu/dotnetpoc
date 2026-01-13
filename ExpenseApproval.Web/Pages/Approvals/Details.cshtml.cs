using System.ComponentModel.DataAnnotations;
using ExpenseApproval.Web.Data;
using ExpenseApproval.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ExpenseApproval.Web.Pages.Approvals;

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

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [StringLength(1000)]
        public string? DecisionComment { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var userId = _userManager.GetUserId(User);
        var expense = await _db.ExpenseRequests
            .AsNoTracking()
            .Include(e => e.Owner)
            .SingleOrDefaultAsync(e => e.Id == id);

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

        Expense = expense;
        return Page();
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
        if (!ModelState.IsValid)
        {
            return await OnGetAsync(id);
        }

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
        expense.ApproverUserId = userId;
        expense.DecidedAt = DateTime.UtcNow;
        expense.DecisionComment = Input.DecisionComment;
        await _db.SaveChangesAsync();

        return RedirectToPage("/Approvals/Index");
    }
}
