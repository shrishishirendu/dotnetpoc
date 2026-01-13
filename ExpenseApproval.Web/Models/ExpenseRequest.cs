using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpenseApproval.Web.Models;

public class ExpenseRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string OwnerUserId { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    [Precision(18, 2)]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime SpentOnDate { get; set; }

    public ExpenseStatus Status { get; set; } = ExpenseStatus.Draft;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? SubmittedAt { get; set; }

    public DateTime? DecidedAt { get; set; }

    public IdentityUser? Owner { get; set; }

    public string? ApproverUserId { get; set; }

    public IdentityUser? Approver { get; set; }

    public string? DecisionComment { get; set; }
}
