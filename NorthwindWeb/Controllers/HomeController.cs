using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Models;

namespace NorthwindWeb.Controllers;

public class HomeController : Controller
{
    private readonly NorthwindContext _context;

    public HomeController(NorthwindContext context)
    {
        _context = context;
    }

    // El dashboard muestra información del negocio: requiere iniciar sesión
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var model = new DashboardViewModel
        {
            TotalProducts = await _context.Products.CountAsync(),
            TotalCustomers = await _context.Customers.CountAsync(),
            TotalOrders = await _context.Orders.CountAsync(),
            TotalCategories = await _context.Categories.CountAsync(),
            TotalEmployees = await _context.Employees.CountAsync(),
            TotalSuppliers = await _context.Suppliers.CountAsync(),

            RecentOrders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .OrderByDescending(o => o.OrderDate)
                .Take(6)
                .ToListAsync(),

            FeaturedProducts = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.UnitPrice)
                .Take(6)
                .ToListAsync(),

            Categories = await _context.Categories
                .Select(c => new CategorySummary
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    ProductCount = c.Products.Count
                })
                .ToListAsync()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
