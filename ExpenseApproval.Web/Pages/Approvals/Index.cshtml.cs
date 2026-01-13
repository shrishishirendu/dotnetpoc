using ExpenseApproval.Web.Data;
using ExpenseApproval.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ExpenseApproval.Web.Pages.Approvals;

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

    public IList<ExpenseRequest> PendingApprovals { get; private set; } = new List<ExpenseRequest>();

    public async Task OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);

        PendingApprovals = await _db.ExpenseRequests
            .AsNoTracking()
            .Include(e => e.Owner)
            .Where(e => e.Status == ExpenseStatus.Submitted && e.OwnerUserId != userId)
            .OrderBy(e => e.SubmittedAt)
            .ToListAsync();
    }
}
