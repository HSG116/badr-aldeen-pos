namespace BadrAlDeen.Domain.Entities;

public class Product : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string? ImagePath { get; set; }
    public decimal CostPrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal Stock { get; set; }
    public decimal MinimumStock { get; set; } = 5;
    public string Unit { get; set; } = "كغ";
    public bool IsActive { get; set; } = true;
    public decimal TaxRate { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<InvoiceItem> InvoiceItems { get; set; } = new List<InvoiceItem>();

    public bool IsLowStock => Stock <= MinimumStock;
}
