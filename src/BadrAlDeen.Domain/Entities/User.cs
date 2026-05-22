namespace BadrAlDeen.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PinCode { get; set; }
    public string Role { get; set; } = "Cashier";
    public string? AvatarPath { get; set; }
    public bool IsActive { get; set; } = true;
    public UserPermissions Permissions { get; set; } = new();

    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}

public class UserPermissions
{
    public bool CanAccessPOS { get; set; } = true;
    public bool CanAccessInventory { get; set; }
    public bool CanAccessCustomers { get; set; }
    public bool CanAccessSuppliers { get; set; }
    public bool CanAccessReports { get; set; }
    public bool CanAccessSettings { get; set; }
    public bool CanProcessReturns { get; set; }
    public bool CanApplyDiscounts { get; set; }
    public bool CanDeleteInvoices { get; set; }
}
