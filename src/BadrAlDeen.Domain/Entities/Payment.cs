namespace BadrAlDeen.Domain.Entities;

public class Payment : BaseEntity
{
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.Now;
    public string PaymentType { get; set; } = "Receipt";
    public string? Notes { get; set; }

    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
