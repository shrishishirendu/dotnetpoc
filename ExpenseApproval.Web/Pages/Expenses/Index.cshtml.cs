using ExpenseApproval.Web.Data;
using ExpenseApproval.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ExpenseApproval.Web.Pages.Expenses;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public IndexModel(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public IList<ExpenseRequest> MyExpenses { get; private set; } = new List<ExpenseRequest>();

    public IList<ExpenseRequest> PendingApprovals { get; private set; } = new List<ExpenseRequest>();

    public async Task OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);

        MyExpenses = await _db.ExpenseRequests
            .AsNoTracking()
            .Where(e => e.OwnerUserId == userId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync();

        PendingApprovals = await _db.ExpenseRequests
            .AsNoTracking()
            .Include(e => e.Owner)
            .Where(e => e.Status == ExpenseStatus.Submitted && e.OwnerUserId != userId)
            .OrderBy(e => e.SubmittedAt)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostSubmitAsync(Guid id)
    {
        var userId = _userManager.GetUserId(User);
        var expense = await _db.ExpenseRequests.SingleOrDefaultAsync(e => e.Id == id);
        if (expense == null)
        {
            return NotFound();
        }

        if (!expense.IsOwner(userId))
        {
            return Forbid();
        }

        if (!expense.CanSubmit(userId))
        {
            return BadRequest("Only draft expenses can be submitted.");
        }

        expense.Status = ExpenseStatus.Submitted;
        expense.SubmittedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return RedirectToPage();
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
            return BadRequest("Only submitted expenses can be decided.");
        }

        expense.Status = decision;
        expense.DecidedAt = DateTime.UtcNow;
        expense.ApproverUserId = userId;
        await _db.SaveChangesAsync();

        return RedirectToPage();
    }
}
