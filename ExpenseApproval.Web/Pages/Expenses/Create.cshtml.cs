using System.ComponentModel.DataAnnotations;
using ExpenseApproval.Web.Data;
using ExpenseApproval.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExpenseApproval.Web.Pages.Expenses;

[Authorize]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _userManager;

    public CreateModel(ApplicationDbContext db, UserManager<IdentityUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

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

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            return Challenge();
        }

        var expense = new ExpenseRequest
        {
            Description = Input.Description,
            Amount = Input.Amount,
            SpentOnDate = Input.SpentOnDate!.Value.Date,
            OwnerUserId = userId,
            Status = ExpenseStatus.Draft,
            CreatedAt = DateTime.UtcNow
        };

        _db.ExpenseRequests.Add(expense);
        await _db.SaveChangesAsync();

        return RedirectToPage("/Expenses/Index");
    }
}
