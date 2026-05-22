using System.Collections.ObjectModel;
using BadrAlDeen.Application.Interfaces;
using BadrAlDeen.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BadrAlDeen.WPF.ViewModels;

public partial class InventoryViewModel : ViewModelBase
{
    private readonly IProductService _productService;

    [ObservableProperty]
    private ObservableCollection<Product> _products = new();

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private bool _showAddPanel;

    [ObservableProperty]
    private Product _editingProduct = new();

    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private Category? _selectedFilterCategory;

    public InventoryViewModel(IProductService productService)
    {
        _productService = productService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            var products = await _productService.GetAllProductsAsync();
            Products = new ObservableCollection<Product>(products);

            var categories = await _productService.GetAllCategoriesAsync();
            Categories = new ObservableCollection<Category>(categories);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void OpenAddPanel()
    {
        EditingProduct = new Product();
        IsEditing = false;
        ShowAddPanel = true;
    }

    [RelayCommand]
    private void OpenEditPanel(Product product)
    {
        EditingProduct = product;
        IsEditing = true;
        ShowAddPanel = true;
    }

    [RelayCommand]
    private void ClosePanel()
    {
        ShowAddPanel = false;
    }

    [RelayCommand]
    private async Task SaveProductAsync()
    {
        IsLoading = true;
        try
        {
            if (IsEditing)
            {
                await _productService.UpdateProductAsync(EditingProduct);
            }
            else
            {
                await _productService.AddProductAsync(EditingProduct);
            }

            ShowAddPanel = false;
            await LoadDataAsync();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task DeleteProductAsync(Product product)
    {
        await _productService.DeleteProductAsync(product.Id);
        await LoadDataAsync();
    }

    [RelayCommand]
    private async Task FilterByCategoryAsync(Category? category)
    {
        SelectedFilterCategory = category;
        IsLoading = true;
        try
        {
            IEnumerable<Product> products;
            if (category == null)
                products = await _productService.GetAllProductsAsync();
            else
                products = await _productService.GetProductsByCategoryAsync(category.Id);

            Products = new ObservableCollection<Product>(products);
        }
        finally
        {
            IsLoading = false;
        }
    }
}
