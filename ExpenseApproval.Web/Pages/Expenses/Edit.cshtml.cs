using System.ComponentModel.DataAnnotations;
using ExpenseApproval.Web.Data;
using ExpenseApproval.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ExpenseApproval.Web.Pages.Expenses;

[Authorize]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public EditModel(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public Guid ExpenseId { get; private set; }

    public class InputModel
    {
        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, 1000000)]
        public decimal Amount { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime? SpentOnDate { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var userId = _userManager.GetUserId(User);
        var expense = await _db.ExpenseRequests.AsNoTracking().SingleOrDefaultAsync(e => e.Id == id);
        if (expense == null)
        {
            return NotFound();
        }

        if (!expense.CanEditDraft(userId))
        {
            return Forbid();
        }

        ExpenseId = expense.Id;
        Input = new InputModel
        {
            Description = expense.Description,
            Amount = expense.Amount,
            SpentOnDate = expense.SpentOnDate
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        if (!ModelState.IsValid)
        {
            ExpenseId = id;
            return Page();
        }

        var userId = _userManager.GetUserId(User);
        var expense = await _db.ExpenseRequests.SingleOrDefaultAsync(e => e.Id == id);
        if (expense == null)
        {
            return NotFound();
        }

        if (!expense.CanEditDraft(userId))
        {
            return Forbid();
        }

        expense.Description = Input.Description;
        expense.Amount = Input.Amount;
        expense.SpentOnDate = Input.SpentOnDate!.Value.Date;
        await _db.SaveChangesAsync();

        return RedirectToPage("/Expenses/Index");
    }
}
