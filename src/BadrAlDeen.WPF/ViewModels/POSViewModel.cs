using System.Collections.ObjectModel;
using BadrAlDeen.Application.Interfaces;
using BadrAlDeen.Domain.Entities;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BadrAlDeen.WPF.ViewModels;

public partial class CartItem : ObservableObject
{
    [ObservableProperty] private Product _product = null!;
    [ObservableProperty] private decimal _quantity = 1;
    [ObservableProperty] private decimal _lineTotal;

    partial void OnQuantityChanged(decimal value)
    {
        LineTotal = value * Product.SalePrice;
    }
}

public partial class POSViewModel : ViewModelBase
{
    private readonly IProductService _productService;
    private readonly IInvoiceService _invoiceService;

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    private Category? _selectedCategory;

    [ObservableProperty]
    private ObservableCollection<Product> _products = new();

    [ObservableProperty]
    private ObservableCollection<CartItem> _cartItems = new();

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private decimal _cartTotal;

    [ObservableProperty]
    private decimal _cartTax;

    [ObservableProperty]
    private decimal _cartDiscount;

    [ObservableProperty]
    private decimal _cartGrandTotal;

    [ObservableProperty]
    private bool _showPaymentModal;

    [ObservableProperty]
    private string _selectedPaymentMethod = "Cash";

    [ObservableProperty]
    private decimal _paidAmount;

    [ObservableProperty]
    private decimal _changeAmount;

    [ObservableProperty]
    private int? _selectedCustomerId;

    public POSViewModel(IProductService productService, IInvoiceService invoiceService)
    {
        _productService = productService;
        _invoiceService = invoiceService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var categories = await _productService.GetAllCategoriesAsync();
        Categories = new ObservableCollection<Category>(categories);

        var products = await _productService.GetAllProductsAsync();
        Products = new ObservableCollection<Product>(products);
    }

    [RelayCommand]
    private async Task SelectCategoryAsync(Category? category)
    {
        SelectedCategory = category;
        if (category == null)
        {
            var all = await _productService.GetAllProductsAsync();
            Products = new ObservableCollection<Product>(all);
        }
        else
        {
            var filtered = await _productService.GetProductsByCategoryAsync(category.Id);
            Products = new ObservableCollection<Product>(filtered);
        }
    }

    [RelayCommand]
    private void AddToCart(Product product)
    {
        var existing = CartItems.FirstOrDefault(c => c.Product.Id == product.Id);
        if (existing != null)
        {
            existing.Quantity += 1;
        }
        else
        {
            CartItems.Add(new CartItem
            {
                Product = product,
                Quantity = 1,
                LineTotal = product.SalePrice
            });
        }
        RecalculateCart();
    }

    [RelayCommand]
    private void IncrementQuantity(CartItem item)
    {
        item.Quantity += 1;
        RecalculateCart();
    }

    [RelayCommand]
    private void DecrementQuantity(CartItem item)
    {
        if (item.Quantity > 1)
        {
            item.Quantity -= 1;
            RecalculateCart();
        }
    }

    [RelayCommand]
    private void RemoveFromCart(CartItem item)
    {
        CartItems.Remove(item);
        RecalculateCart();
    }

    [RelayCommand]
    private void ClearCart()
    {
        CartItems.Clear();
        RecalculateCart();
    }

    private void RecalculateCart()
    {
        CartTotal = CartItems.Sum(i => i.LineTotal);
        CartTax = CartTotal * 0.15m;
        CartGrandTotal = CartTotal + CartTax - CartDiscount;
        ChangeAmount = PaidAmount - CartGrandTotal;
    }

    [RelayCommand]
    private void OpenPaymentModal()
    {
        if (CartItems.Count == 0) return;
        PaidAmount = CartGrandTotal;
        ChangeAmount = 0;
        ShowPaymentModal = true;
    }

    [RelayCommand]
    private void ClosePaymentModal()
    {
        ShowPaymentModal = false;
    }

    [RelayCommand]
    private void SelectPaymentMethod(string method)
    {
        SelectedPaymentMethod = method;
    }

    partial void OnPaidAmountChanged(decimal value)
    {
        ChangeAmount = value - CartGrandTotal;
    }

    [RelayCommand]
    private async Task CompleteSaleAsync()
    {
        if (CartItems.Count == 0) return;

        IsLoading = true;
        try
        {
            var invoice = new Invoice
            {
                InvoiceDate = DateTime.Now,
                SubTotal = CartTotal,
                TaxAmount = CartTax,
                DiscountAmount = CartDiscount,
                TotalAmount = CartGrandTotal,
                PaidAmount = PaidAmount,
                ChangeAmount = ChangeAmount > 0 ? ChangeAmount : 0,
                PaymentMethod = SelectedPaymentMethod,
                CustomerId = SelectedCustomerId,
                UserId = 1,
                Items = CartItems.Select(c => new InvoiceItem
                {
                    ProductId = c.Product.Id,
                    Quantity = c.Quantity,
                    UnitPrice = c.Product.SalePrice,
                    TotalPrice = c.LineTotal
                }).ToList()
            };

            await _invoiceService.CreateInvoiceAsync(invoice);

            CartItems.Clear();
            RecalculateCart();
            ShowPaymentModal = false;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SearchProductAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery)) return;

        var product = await _productService.GetProductByBarcodeAsync(SearchQuery);
        product ??= await _productService.SearchProductAsync(SearchQuery);

        if (product != null)
        {
            AddToCart(product);
            SearchQuery = string.Empty;
        }
    }

    [RelayCommand]
    private void NewInvoice()
    {
        CartItems.Clear();
        RecalculateCart();
        SearchQuery = string.Empty;
        SelectedCustomerId = null;
    }
}
