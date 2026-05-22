using BadrAlDeen.Application.Interfaces;
using BadrAlDeen.Domain.Entities;
using BadrAlDeen.Domain.Interfaces;

namespace BadrAlDeen.Application.Services;

public class InvoiceService : IInvoiceService
{
    private readonly IUnitOfWork _unitOfWork;

    public InvoiceService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Invoice> CreateInvoiceAsync(Invoice invoice)
    {
        invoice.InvoiceNumber = await GenerateInvoiceNumberAsync();
        var created = await _unitOfWork.Invoices.AddAsync(invoice);

        foreach (var item in invoice.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product != null)
            {
                product.Stock -= item.Quantity;
                await _unitOfWork.Products.UpdateAsync(product);
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return created;
    }

    public async Task<IEnumerable<Invoice>> GetTodayInvoicesAsync()
    {
        var today = DateTime.Today;
        return await _unitOfWork.Invoices.FindAsync(i => i.InvoiceDate.Date == today && !i.IsDeleted);
    }

    public async Task<IEnumerable<Invoice>> GetRecentInvoicesAsync(int count = 5)
    {
        var invoices = await _unitOfWork.Invoices.FindAsync(i => !i.IsDeleted);
        return invoices.OrderByDescending(i => i.CreatedAt).Take(count);
    }

    public async Task<IEnumerable<Invoice>> GetInvoicesByDateRangeAsync(DateTime from, DateTime to)
    {
        return await _unitOfWork.Invoices.FindAsync(i =>
            i.InvoiceDate.Date >= from.Date && i.InvoiceDate.Date <= to.Date && !i.IsDeleted);
    }

    public async Task<string> GenerateInvoiceNumberAsync()
    {
        var today = DateTime.Today;
        var count = await _unitOfWork.Invoices.CountAsync(i => i.InvoiceDate.Date == today);
        return $"INV-{today:yyyyMMdd}-{(count + 1):D4}";
    }

    public async Task<decimal> GetTodaySalesAsync()
    {
        var invoices = await GetTodayInvoicesAsync();
        return invoices.Sum(i => i.TotalAmount);
    }

    public async Task<decimal> GetTodayProfitAsync()
    {
        var invoices = await GetTodayInvoicesAsync();
        return invoices.Sum(i => i.TotalAmount - i.Items.Sum(item => item.Quantity * item.UnitPrice * 0.7m));
    }

    public async Task<int> GetTodayInvoiceCountAsync()
    {
        return await _unitOfWork.Invoices.CountAsync(i => i.InvoiceDate.Date == DateTime.Today && !i.IsDeleted);
    }

    public async Task<Dictionary<string, decimal>> GetWeeklySalesAsync()
    {
        var result = new Dictionary<string, decimal>();
        for (int i = 6; i >= 0; i--)
        {
            var date = DateTime.Today.AddDays(-i);
            var dayInvoices = await _unitOfWork.Invoices.FindAsync(inv =>
                inv.InvoiceDate.Date == date && !inv.IsDeleted);
            var dayName = date.ToString("ddd");
            result[dayName] = dayInvoices.Sum(inv => inv.TotalAmount);
        }
        return result;
    }
}
