using BadrAlDeen.Application.Interfaces;
using BadrAlDeen.Domain.Entities;
using BadrAlDeen.Domain.Interfaces;

namespace BadrAlDeen.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        return await _unitOfWork.Products.FindAsync(p => p.IsActive && !p.IsDeleted);
    }

    public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
    {
        return await _unitOfWork.Products.FindAsync(p => p.CategoryId == categoryId && p.IsActive && !p.IsDeleted);
    }

    public async Task<Product?> GetProductByBarcodeAsync(string barcode)
    {
        var products = await _unitOfWork.Products.FindAsync(p => p.Barcode == barcode && p.IsActive);
        return products.FirstOrDefault();
    }

    public async Task<Product?> SearchProductAsync(string query)
    {
        var products = await _unitOfWork.Products.FindAsync(p =>
            (p.Name.Contains(query) || p.Code.Contains(query) || (p.Barcode != null && p.Barcode.Contains(query)))
            && p.IsActive && !p.IsDeleted);
        return products.FirstOrDefault();
    }

    public async Task<Product> AddProductAsync(Product product)
    {
        return await _unitOfWork.Products.AddAsync(product);
    }

    public async Task UpdateProductAsync(Product product)
    {
        product.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Products.UpdateAsync(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product != null)
        {
            product.IsDeleted = true;
            await _unitOfWork.Products.UpdateAsync(product);
            await _unitOfWork.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
    {
        return await _unitOfWork.Products.FindAsync(p => p.Stock <= p.MinimumStock && p.IsActive && !p.IsDeleted);
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _unitOfWork.Categories.FindAsync(c => !c.IsDeleted);
    }
}
