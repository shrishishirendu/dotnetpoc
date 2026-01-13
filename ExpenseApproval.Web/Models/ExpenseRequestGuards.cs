namespace ExpenseApproval.Web.Models;

public static class ExpenseRequestGuards
{
    public static bool IsOwner(this ExpenseRequest expense, string? userId)
    {
        return !string.IsNullOrWhiteSpace(userId) && expense.OwnerUserId == userId;
    }

    public static bool CanEditDraft(this ExpenseRequest expense, string? userId)
    {
        return expense.Status == ExpenseStatus.Draft && expense.IsOwner(userId);
    }

    public static bool CanSubmit(this ExpenseRequest expense, string? userId)
    {
        return expense.Status == ExpenseStatus.Draft && expense.IsOwner(userId);
    }

    public static bool CanDecide(this ExpenseRequest expense, string? userId)
    {
        return expense.Status == ExpenseStatus.Submitted && !expense.IsOwner(userId);
    }
}
