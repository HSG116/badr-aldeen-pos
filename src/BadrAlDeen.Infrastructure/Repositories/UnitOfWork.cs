using BadrAlDeen.Domain.Entities;
using BadrAlDeen.Domain.Interfaces;
using BadrAlDeen.Infrastructure.Data;

namespace BadrAlDeen.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Products = new Repository<Product>(context);
        Categories = new Repository<Category>(context);
        Customers = new Repository<Customer>(context);
        Suppliers = new Repository<Supplier>(context);
        Invoices = new Repository<Invoice>(context);
        InvoiceItems = new Repository<InvoiceItem>(context);
        PurchaseInvoices = new Repository<PurchaseInvoice>(context);
        Users = new Repository<User>(context);
        Payments = new Repository<Payment>(context);
        Expenses = new Repository<Expense>(context);
    }

    public IRepository<Product> Products { get; }
    public IRepository<Category> Categories { get; }
    public IRepository<Customer> Customers { get; }
    public IRepository<Supplier> Suppliers { get; }
    public IRepository<Invoice> Invoices { get; }
    public IRepository<InvoiceItem> InvoiceItems { get; }
    public IRepository<PurchaseInvoice> PurchaseInvoices { get; }
    public IRepository<User> Users { get; }
    public IRepository<Payment> Payments { get; }
    public IRepository<Expense> Expenses { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
