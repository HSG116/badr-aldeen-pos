using BadrAlDeen.Domain.Entities;

namespace BadrAlDeen.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
    Task<Product?> GetProductByBarcodeAsync(string barcode);
    Task<Product?> SearchProductAsync(string query);
    Task<Product> AddProductAsync(Product product);
    Task UpdateProductAsync(Product product);
    Task DeleteProductAsync(int id);
    Task<IEnumerable<Product>> GetLowStockProductsAsync();
    Task<IEnumerable<Category>> GetAllCategoriesAsync();
}
