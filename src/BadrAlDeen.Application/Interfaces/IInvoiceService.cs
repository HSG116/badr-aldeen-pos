using BadrAlDeen.Domain.Entities;

namespace BadrAlDeen.Application.Interfaces;

public interface IInvoiceService
{
    Task<Invoice> CreateInvoiceAsync(Invoice invoice);
    Task<IEnumerable<Invoice>> GetTodayInvoicesAsync();
    Task<IEnumerable<Invoice>> GetRecentInvoicesAsync(int count = 5);
    Task<IEnumerable<Invoice>> GetInvoicesByDateRangeAsync(DateTime from, DateTime to);
    Task<string> GenerateInvoiceNumberAsync();
    Task<decimal> GetTodaySalesAsync();
    Task<decimal> GetTodayProfitAsync();
    Task<int> GetTodayInvoiceCountAsync();
    Task<Dictionary<string, decimal>> GetWeeklySalesAsync();
}
