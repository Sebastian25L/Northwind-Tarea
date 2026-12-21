using System.Collections.Generic;

namespace NorthwindWeb.Models;

public class DashboardViewModel
{
    public int TotalProducts { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalOrders { get; set; }
    public int TotalCategories { get; set; }
    public int TotalEmployees { get; set; }
    public int TotalSuppliers { get; set; }

    public List<Order> RecentOrders { get; set; } = new();
    public List<Product> FeaturedProducts { get; set; } = new();
    public List<CategorySummary> Categories { get; set; } = new();
}

public class CategorySummary
{
    public short CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
    public string? Description { get; set; }
    public int ProductCount { get; set; }
}
