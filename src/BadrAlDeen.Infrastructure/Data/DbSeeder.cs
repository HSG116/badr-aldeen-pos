using BadrAlDeen.Application.Services;
using BadrAlDeen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadrAlDeen.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Users.AnyAsync()) return;

        var admin = new User
        {
            FullName = "مدير النظام",
            Username = "admin",
            PasswordHash = AuthService.HashPassword("admin"),
            PinCode = "1234",
            Role = "Admin",
            IsActive = true,
            Permissions = new UserPermissions
            {
                CanAccessPOS = true,
                CanAccessInventory = true,
                CanAccessCustomers = true,
                CanAccessSuppliers = true,
                CanAccessReports = true,
                CanAccessSettings = true,
                CanProcessReturns = true,
                CanApplyDiscounts = true,
                CanDeleteInvoices = true
            }
        };

        var cashier = new User
        {
            FullName = "كاشير 1",
            Username = "cashier",
            PasswordHash = AuthService.HashPassword("1234"),
            PinCode = "5678",
            Role = "Cashier",
            IsActive = true,
            Permissions = new UserPermissions
            {
                CanAccessPOS = true,
                CanProcessReturns = true
            }
        };

        context.Users.AddRange(admin, cashier);

        var categories = new[]
        {
            new Category { Name = "مكسرات", SortOrder = 1 },
            new Category { Name = "تمور", SortOrder = 2 },
            new Category { Name = "قهوة", SortOrder = 3 },
            new Category { Name = "شوكولاتة", SortOrder = 4 },
            new Category { Name = "هدايا", SortOrder = 5 },
        };
        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();

        var products = new[]
        {
            new Product { Code = "P001", Name = "فستق حلبي محمص", Barcode = "6281234001", SalePrice = 120, CostPrice = 85, Stock = 50, CategoryId = categories[0].Id, Unit = "كغ" },
            new Product { Code = "P002", Name = "كاجو محمص مملح", Barcode = "6281234002", SalePrice = 95, CostPrice = 65, Stock = 30, CategoryId = categories[0].Id, Unit = "كغ" },
            new Product { Code = "P003", Name = "لوز محمص", Barcode = "6281234003", SalePrice = 85, CostPrice = 55, Stock = 45, CategoryId = categories[0].Id, Unit = "كغ" },
            new Product { Code = "P004", Name = "جوز عين الجمل", Barcode = "6281234004", SalePrice = 110, CostPrice = 75, Stock = 25, CategoryId = categories[0].Id, Unit = "كغ" },
            new Product { Code = "P005", Name = "بندق محمص", Barcode = "6281234005", SalePrice = 100, CostPrice = 70, Stock = 3, MinimumStock = 5, CategoryId = categories[0].Id, Unit = "كغ" },
            new Product { Code = "P006", Name = "تمر مجدول", Barcode = "6281234006", SalePrice = 75, CostPrice = 45, Stock = 60, CategoryId = categories[1].Id, Unit = "كغ" },
            new Product { Code = "P007", Name = "تمر عجوة المدينة", Barcode = "6281234007", SalePrice = 90, CostPrice = 55, Stock = 40, CategoryId = categories[1].Id, Unit = "كغ" },
            new Product { Code = "P008", Name = "قهوة عربية فاخرة", Barcode = "6281234008", SalePrice = 65, CostPrice = 35, Stock = 100, CategoryId = categories[2].Id, Unit = "كغ" },
            new Product { Code = "P009", Name = "قهوة تركية", Barcode = "6281234009", SalePrice = 55, CostPrice = 30, Stock = 80, CategoryId = categories[2].Id, Unit = "كغ" },
            new Product { Code = "P010", Name = "شوكولاتة فاخرة مشكلة", Barcode = "6281234010", SalePrice = 130, CostPrice = 90, Stock = 2, MinimumStock = 5, CategoryId = categories[3].Id, Unit = "علبة" },
            new Product { Code = "P011", Name = "علبة هدايا فاخرة كبيرة", Barcode = "6281234011", SalePrice = 250, CostPrice = 160, Stock = 15, CategoryId = categories[4].Id, Unit = "علبة" },
            new Product { Code = "P012", Name = "علبة هدايا متوسطة", Barcode = "6281234012", SalePrice = 150, CostPrice = 95, Stock = 20, CategoryId = categories[4].Id, Unit = "علبة" },
        };
        context.Products.AddRange(products);

        var customers = new[]
        {
            new Customer { Name = "عميل نقدي عام", Phone = "-" },
            new Customer { Name = "أحمد محمد", Phone = "0501234567", Balance = 500 },
            new Customer { Name = "شركة الهلال التجارية", Phone = "0112345678", Balance = 2500 },
        };
        context.Customers.AddRange(customers);

        var suppliers = new[]
        {
            new Supplier { Name = "مزارع السعودية للتمور", Phone = "0551112222" },
            new Supplier { Name = "شركة المكسرات الدولية", Phone = "0559998888", Balance = -3000 },
        };
        context.Suppliers.AddRange(suppliers);

        await context.SaveChangesAsync();
    }
}
