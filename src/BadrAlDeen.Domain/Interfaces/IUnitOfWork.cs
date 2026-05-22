using BadrAlDeen.Domain.Entities;

namespace BadrAlDeen.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<Product> Products { get; }
    IRepository<Category> Categories { get; }
    IRepository<Customer> Customers { get; }
    IRepository<Supplier> Suppliers { get; }
    IRepository<Invoice> Invoices { get; }
    IRepository<InvoiceItem> InvoiceItems { get; }
    IRepository<PurchaseInvoice> PurchaseInvoices { get; }
    IRepository<User> Users { get; }
    IRepository<Payment> Payments { get; }
    IRepository<Expense> Expenses { get; }
    Task<int> SaveChangesAsync();
}
