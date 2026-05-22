namespace BadrAlDeen.Domain.Entities;

public class Expense : BaseEntity
{
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; } = DateTime.Now;
    public string Category { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
