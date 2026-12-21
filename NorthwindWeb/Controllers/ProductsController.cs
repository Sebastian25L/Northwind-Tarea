using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Models;
using NorthwindWeb.Security;
using NorthwindWeb.Services;
using Microsoft.AspNetCore.Authorization;

namespace NorthwindWeb.Controllers
{
    // Requisito base del módulo (aplica a Index y Details)
    [Authorize(Roles = RolesApp.Todos)]
    public class ProductsController : Controller
    {
        private readonly NorthwindContext _context;
        private readonly StockNotificationService _stockNotifier;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            NorthwindContext context,
            StockNotificationService stockNotifier,
            ILogger<ProductsController> logger)
        {
            _context = context;
            _stockNotifier = stockNotifier;
            _logger = logger;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            /*
            ViewBag.TotalProducts = await _context.Products.CountAsync(); 
            ViewBag.ConStockProducts = await _context.Products.CountAsync(p => p.UnitsInStock > 0);

            decimal? promedio = await _context.Products.AverageAsync(p => p.UnitPrice);

            ViewBag.PromedioBag = promedio?.ToString("N2") ?? "Sin Datos";
            */
            /*
            var products = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Where(p => p.UnitsInStock > 0)
            .OrderByDescending(p => p.UnitPrice)
            .ThenBy(p => p.ProductName)
            .Take(10);
            */
            /*
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Category != null && p.Category.CategoryName == "Beverages")
                .OrderByDescending(p => p.UnitPrice)
                .ThenBy(p => p.ProductName);
            */
            /*
            var resultado = _context.Products
                .Join(_context.Categories,
                    p => p.CategoryId,
                    c => c.CategoryId,
                    (p, c) => new { p.ProductName, c.CategoryName })
                .OrderDescending(pc => pc.ProductName)
                .Take(5)
                .ToListAsync();

            ViewBag.ResultadoJoin = resultado
            .Select(x => $"{x.ProductName} — {x.CategoryName}")
            .ToList();
             */  
            /* 
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 30)
                .OrderByDescending(p => p.UnitPrice)
                .ThenBy(p => p.ProductName)
                .Take(6);
            */
            /*
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.ProductName.ToLower().Contains("choco"))
                .Where(p => p.Category.Description.ToLower().Contains("sweet"))
                .OrderBy(p => p.Category.CategoryName)
                .ThenByDescending(p => p.UnitPrice);
            */
            /*
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Supplier.Country == "Japan")
                .Where(p => p.UnitPrice >= 20)
                .OrderByDescending(p => p.UnitPrice)
                .ThenBy(p => p.ProductName)
                .Take(3);
            */
            /*
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.UnitsInStock > 0)
                .Where(p => p.Category.Description.ToLower().Contains("ales"))
                .OrderByDescending(p => p.UnitsInStock)
                .ThenBy(p => p.ProductName)
                .Take(4);
            */
            /*
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Supplier.CompanyName.EndsWith("Ltd."))
                .Where(p => p.UnitPrice > 10)
                .OrderBy(p => p.Supplier.CompanyName)
                .ThenByDescending(p => p.UnitPrice)
                .ThenBy(p => p.ProductName)
                .Take(5);
            */
            /*
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Supplier.City == "Paris")
                .Where(p => p.ProductName.ToLower().EndsWith("e"))
                .OrderBy(p => p.ProductName)
                .Take(3);
            */
            /*
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Supplier.Country == "France")
                .Where(p => p.Category.Description.ToLower().Contains("chees"))
                .OrderBy(p => p.Supplier.CompanyName)
                .ThenByDescending(p => p.UnitPrice);
            */
            /*
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.Category.CategoryName == "Seafood")
                .Where(p => p.Supplier.Country == "Sweden" || p.Supplier.Country == "Germany")
                .OrderBy(p => p.Supplier.Country)
                .ThenByDescending(p => p.UnitPrice)
                .ThenBy(p => p.ProductName);
            */
            /*
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.UnitsInStock > 0)
                .Where(p => p.Supplier.Address.ToLower().Contains("rue"))
                .OrderByDescending(p => p.Supplier.City)
                .ThenBy(p => p.Supplier.CompanyName)
                .ThenByDescending(p => p.UnitPrice);
            */
            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.QuantityPerUnit.ToLower().Contains("bottle"))
            //     .Where(p => p.UnitPrice > 10)
            //     .OrderBy(p => p.Category.CategoryName)
            //     .ThenByDescending(p => p.Supplier.CompanyName)
            //     .ThenByDescending(p => p.UnitPrice)
            //     .Take(5);

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.UnitsInStock > 0)
            //     .OrderByDescending(p => p.UnitPrice)
            //     .ThenBy(p => p.ProductId)
            //     .Skip(4)
            //     .Take(4);

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.UnitPrice > 20)
            //     .OrderBy(p => p.Supplier.CompanyName)
            //     .ThenBy(p => p.ProductName)
            //     .Skip(2)
            //     .Take(3);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Category.Description.ToLower().EndsWith("fish"))
            // .OrderByDescending(p => p.UnitsInStock)
            // .ThenBy (p => p.ProductName)
            // .Take(4);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 30)
            // .OrderByDescending(p => p.UnitPrice)
            // .ThenBy(p => p.ProductName)
            // .Take(6);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.ProductName.ToLower().Contains("choco"))
            // .Where(p => p.Category.Description.ToLower().Contains("sweet"))
            // .OrderBy(p => p.Category.CategoryName)
            // .ThenByDescending(p => p.UnitPrice);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.Country == "Japan")
            // .Where(p => p.UnitPrice >= 20)
            // .OrderByDescending(p => p.UnitPrice)
            // .ThenBy(p => p.ProductName)
            // .Take(3);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.UnitsInStock > 0)
            // .Where(p => p.Category.Description.ToLower().EndsWith("ales"))   
            // .OrderByDescending(p => p.UnitsInStock)
            // .ThenBy(p => p.ProductName)
            // .Take(4);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.CompanyName.EndsWith("Ltd."))
            // .Where(p => p.UnitPrice > 10)
            // .OrderBy(p => p.Supplier.CompanyName)
            // .ThenByDescending(p => p.UnitPrice)
            // .ThenBy(p => p.ProductName)
            // .Take(5);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.City == "Paris")
            // .Where(p => p.ProductName.ToLower().EndsWith("e"))
            // .OrderBy(p => p.ProductName)
            // .Take(3);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.Country == "France")
            // .Where(p => p.Category.Description.ToLower().Contains("chees"))
            // .OrderBy(p => p.Supplier.CompanyName)
            // .ThenByDescending(p => p.UnitPrice);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Category.CategoryName == "Seafood")
            // .Where(p => p.Supplier.Country == "Sweden" || p.Supplier.Country == "Germany")
            // .OrderBy(p => p.Supplier.Country)
            // .ThenByDescending(p => p.UnitPrice)
            // .ThenBy(p => p.ProductName);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.UnitsInStock > 0)
            // .Where(p => p.Supplier.Address.ToLower().Contains("rue"))
            // .OrderByDescending(p => p.Supplier.City)
            // .ThenBy(p => p.Supplier.CompanyName)
            // .ThenByDescending(p => p.UnitPrice);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.QuantityPerUnit.ToLower().Contains("bottle"))
            // .Where(p => p.UnitPrice > 10)
            // .OrderBy(p => p.Category.CategoryName)
            // .ThenByDescending(p => p.Supplier.CompanyName)
            // .ThenByDescending(p => p.UnitPrice)
            // .Take(5);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.ContactTitle.ToLower().Contains("sales"))
            // .Where(p => p.UnitPrice > 10)
            // .OrderBy(p => p.Supplier.ContactTitle)
            // .ThenByDescending(p => p.Supplier.Country)
            // .ThenBy(p => p.ProductName);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.Country == "Italy")
            // .Where(p => p.UnitPrice >= 10)
            // .OrderBy(p => p.Supplier.City)
            // .ThenByDescending(p => p.Supplier.CompanyName)
            // .ThenByDescending(p => p.UnitPrice)
            // .Take(6);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.UnitsInStock > 0)
            // .Where(p => p.Category.Description.ToLower().Contains("meats"))
            // .OrderByDescending(p => p.UnitsInStock)
            // .ThenBy(p => p.ProductName);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Category.CategoryName.Contains("/"))
            // .Where(p => p.UnitPrice > 20)
            // .OrderByDescending(p => p.Category.CategoryName)
            // .ThenByDescending(p => p.UnitPrice)
            // .ThenBy(p => p.ProductName);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.Phone.Contains("("))
            // .Where(p => p.UnitPrice > 40)
            // .OrderBy(p => p.Supplier.Country)
            // .ThenByDescending(p => p.UnitPrice)
            // .Take(6);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.Country == "Brazil")
            // .Where(p => p.Category.Description.ToLower().EndsWith("ales"))
            // .OrderBy(p => p.ProductName)
            // .Take(3);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.CompanyName.Contains("Trading"))   
            // .Where(p => p.UnitPrice > 10)
            // .OrderByDescending(p => p.Supplier.CompanyName)
            // .ThenBy(p => p.Category.CategoryName)
            // .ThenByDescending(p => p.UnitPrice);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.Country == "Canada")
            // .Where(p => p.UnitsInStock > 0)
            // .OrderBy(p => p.Supplier.Region)
            // .ThenByDescending(p => p.Supplier.City)
            // .ThenBy(p => p.ProductName);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Category.Description.ToLower().Contains("desserts"))
            // .Where(p => p.UnitPrice > 20)
            // .OrderByDescending(p => p.UnitPrice)
            // .ThenBy(p => p.ProductName)
            // .Take(4);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.Country == "France")
            // .Where(p => p.ProductName.ToLower().EndsWith("e"))   
            // .Where(p => p.UnitPrice > 15)
            // .OrderBy(p => p.Supplier.CompanyName)
            // .ThenByDescending(p => p.Supplier.City)
            // .ThenByDescending(p => p.UnitPrice);

            // int pagina = 2;
            // int tamanoPagina = 5;
            // int omitidos = (pagina - 1) * tamanoPagina;

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.Category.CategoryName == "Beverages")
            //     .OrderByDescending(p => p.UnitPrice)
            //     .ThenBy(p => p.ProductName)
            //     .Skip(omitidos)
            //     .Take(tamanoPagina);

            // int pagina = 2;
            // int tamanoPagina = 4;
            // int omitidos = (pagina - 1) * tamanoPagina;

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.Category.CategoryName == "Seafood")
            //     .OrderBy(p => p.Supplier.CompanyName)
            //     .ThenByDescending(p => p.UnitPrice)
            //     .ThenBy(p => p.ProductId)
            //     .Skip(omitidos)
            //     .Take(tamanoPagina);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.Country == "France")
            // .OrderByDescending(p => p.Supplier.City)
            // .ThenBy(p => p.Supplier.CompanyName)
            // .ThenBy(p => p.ProductName)
            // .Skip(2)
            // .Take(2);

            // int pagina = 2;
            // int tamanoPagina = 3;
            // int omitidos = (pagina - 1) * tamanoPagina;

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.Supplier.Country == "Germany")
            //     .OrderBy(p => p.Category.CategoryName)
            //     .ThenByDescending(p => p.UnitsInStock)
            //     .ThenBy(p => p.ProductId)
            //     .Skip(omitidos)
            //     .Take(tamanoPagina);

            // int pagina = 3;
            // int tamanoPagina = 5;
            // int omitidos = (pagina - 1) * tamanoPagina;

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.ProductName.ToLower().Contains("a"))
            //     .OrderBy(p => p.ProductName)
            //     .ThenBy(p => p.ProductId)
            //     .Skip(omitidos)
            //     .Take(tamanoPagina);

            // int pagina = 4;
            // int tamanoPagina = 5;
            // int omitidos = (pagina - 1) * tamanoPagina;

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.UnitPrice > 10 && p.UnitsInStock > 0)
            //     .OrderBy(p => p.Category.CategoryName)
            //     .ThenByDescending(p => p.UnitPrice)
            //     .ThenBy(p => p.ProductName)
            //     .Skip(omitidos)
            //     .Take(tamanoPagina);

            // int pagina = 2;
            // int tamanio = 5;

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.Category.CategoryName == "Confections")
            //     .OrderByDescending(p => p.UnitPrice)
            //     .ThenBy(p => p.ProductName)
            //     .Skip((pagina - 1) * tamanio)
            //     .Take(tamanio);

            // ViewBag.Total = await _context.Products
            //     .CountAsync(p => p.Category.CategoryName == "Confections");
            // ViewBag.Pagina = pagina;
            // ViewBag.Tamanio = tamanio;
            // ViewBag.Omitidos = (pagina - 1) * tamanio;

            // int pagina = 2;
            // int tamanoPagina = 4;
            // int omitidos = (pagina - 1) * tamanoPagina;

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.UnitPrice >= 20 && p.UnitsInStock > 0)
            //     .OrderByDescending(p => p.UnitsInStock)
            //     .ThenBy(p => p.UnitPrice)
            //     .ThenBy(p => p.ProductId)
            //     .Skip(omitidos)
            //     .Take(tamanoPagina);

            // var products = _context.Products
            // .Include(p => p.Category)
            // .Include(p => p.Supplier)
            // .Where(p => p.Supplier.Country == "UK")
            // .OrderBy(p => p.Supplier.CompanyName)
            // .ThenByDescending(p => p.ProductName)
            // .Skip(2)
            // .Take(2);

            // int pagina = 3;
            // int tamanoPagina = 3;
            // int omitidos = (pagina - 1) * tamanoPagina;

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.Supplier.Country == "USA")
            //     .OrderBy(p => p.Supplier.City)
            //     .ThenByDescending(p => p.ProductName)
            //     .ThenBy(p => p.ProductId)
            //     .Skip(omitidos)
            //     .Take(tamanoPagina);

            // ViewBag.Total = await _context.Products.CountAsync();
            // ViewBag.ConStock = await _context.Products.CountAsync(p => p.UnitsInStock > 0);
            // ViewBag.Mayor30 = await _context.Products.CountAsync(p => p.UnitPrice > 30);

            // // Listado: los 5 productos más caros con stock
            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.UnitsInStock > 0)
            //     .OrderByDescending(p => p.UnitPrice)
            //     .ThenBy(p => p.ProductName)
            //     .Take(5);

            // var reporte = await _context.Categories
            //     .Select(c => new
            //     {
            //         c.CategoryName,
            //         Cantidad = c.Products.Count()
            //     })
            //     .OrderByDescending(x => x.Cantidad)
            //     .ThenBy(x => x.CategoryName)
            //     .ToListAsync();

            // ViewBag.Categorias = reporte
            //     .Select(x => $"{x.CategoryName} — {x.Cantidad} productos")
            //     .ToList();

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.Category.CategoryName == "Beverages")
            //     .OrderByDescending(p => p.UnitPrice)
            //     .ThenBy(p => p.ProductName)
            //     .Take(5);

            //     var topProveedores = await _context.Suppliers
            //     .Select(s => new
            //     {
            //         s.CompanyName,
            //         Cantidad = s.Products.Count()
            //     })
            //     .OrderByDescending(x => x.Cantidad)
            //     .ThenBy(x => x.CompanyName)
            //     .Take(5)
            //     .ToListAsync();

            // ViewBag.Proveedores = topProveedores
            //     .Select(x => $"{x.CompanyName} — {x.Cantidad} productos")
            //     .ToList();

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.Supplier.Country == "France")
            //     .OrderBy(p => p.ProductName)
            //     .Take(5);

            //  var reporte = await _context.Products
            //     .GroupBy(p => p.Category.CategoryName)
            //     .Select(g => new
            //     {
            //         Categoria = g.Key,
            //         Unidades = g.Sum(p => (int)(p.UnitsInStock ?? 0)),
            //         Productos = g.Count()
            //     })
            //     .OrderByDescending(x => x.Unidades)
            //     .ThenBy(x => x.Categoria)
            //     .ToListAsync();

            // ViewBag.StockCategorias = reporte
            //     .Select(x => $"{x.Categoria} — {x.Unidades} unidades en stock — {x.Productos} productos")
            //     .ToList();

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .OrderByDescending(p => p.UnitsInStock)
            //     .ThenBy(p => p.ProductName)
            //     .Take(5);

            // var reporte = await _context.Products
            //     .GroupBy(p => p.Supplier.Country)
            //     .Select(g => new
            //     {
            //         Pais = g.Key,
            //         Cantidad = g.Count(),
            //         Promedio = g.Average(p => p.UnitPrice)
            //     })
            //     .OrderByDescending(x => x.Cantidad)
            //     .ThenBy(x => x.Pais)
            //     .Take(5)
            //     .ToListAsync();

            // ViewBag.Paises = reporte
            //     .Select(x => $"{x.Pais} — {x.Cantidad} productos — Precio promedio: {x.Promedio:N2}")
            //     .ToList();

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.UnitPrice > 20)
            //     .OrderByDescending(p => p.UnitPrice)
            //     .ThenBy(p => p.ProductName)
            //     .Take(5);

            // var reporte = await _context.Products
            //     .Join(_context.Categories,
            //         p => p.CategoryId,
            //         c => (short?)c.CategoryId,
            //         (p, c) => new
            //         {
            //             p.ProductName,
            //             c.CategoryName,
            //             p.UnitPrice
            //         })
            //     .OrderByDescending(x => x.UnitPrice)
            //     .ThenBy(x => x.ProductName)
            //     .Take(7)
            //     .ToListAsync();

            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"{x.ProductName} — {x.CategoryName} — ${x.UnitPrice:N2}")
            //     .ToList();

            // return View(new List<Product>());

            // var reporte = await _context.Products
            //     .Join(_context.Suppliers,
            //         p => p.SupplierId,
            //         s => (short?)s.SupplierId,
            //         (p, s) => new
            //         {
            //             p.ProductName,
            //             s.CompanyName,
            //             s.City,
            //             s.Country,
            //             p.UnitPrice
            //         })
            //     .Where(x => x.Country == "UK")
            //     .OrderBy(x => x.City)
            //     .ThenByDescending(x => x.UnitPrice)
            //     .ThenBy(x => x.ProductName)
            //     .Take(5)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Productos de proveedores de UK (Join Products–Suppliers)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"{x.ProductName} — {x.CompanyName} — {x.City} — ${x.UnitPrice:N2}")
            //     .ToList();

            // return View(new List<Product>());

            //  var reporte = await _context.Categories
            //     .Join(_context.Products,
            //         c => (short?)c.CategoryId,
            //         p => p.CategoryId,
            //         (c, p) => new { c.CategoryName, p.ProductId })
            //     .GroupBy(x => x.CategoryName)
            //     .Select(g => new
            //     {
            //         Categoria = g.Key,
            //         Cantidad = g.Count()
            //     })
            //     .OrderByDescending(x => x.Cantidad)
            //     .ThenBy(x => x.Categoria)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Cantidad de productos por categoría (Join + GroupBy)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"{x.Categoria} — {x.Cantidad} productos")
            //     .ToList();

            // return View(new List<Product>());

            // var reporte = await _context.Suppliers
            //     .Join(_context.Products,
            //         s => (short?)s.SupplierId,
            //         p => p.SupplierId,
            //         (s, p) => new { s.Country, p.ProductId })
            //     .GroupBy(x => x.Country)
            //     .Select(g => new
            //     {
            //         Pais = g.Key,
            //         Cantidad = g.Count()
            //     })
            //     .OrderByDescending(x => x.Cantidad)
            //     .ThenBy(x => x.Pais)
            //     .Take(5)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Top 5 países por cantidad de productos (Join + GroupBy)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"{x.Pais} — {x.Cantidad} productos")
            //     .ToList();

            // return View(new List<Product>());

            //   var reporte = await _context.Products
            //     .Join(_context.Suppliers,
            //         p => p.SupplierId,
            //         s => (short?)s.SupplierId,
            //         (p, s) => new
            //         {
            //             p.ProductName,
            //             s.CompanyName,
            //             s.City,
            //             s.ContactTitle,
            //             s.Country,
            //             p.UnitPrice
            //         })
            //     .Where(x => x.Country == "Germany" && x.UnitPrice > 10)
            //     .OrderBy(x => x.CompanyName)
            //     .ThenByDescending(x => x.UnitPrice)
            //     .ThenBy(x => x.ProductName)
            //     .Take(6)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Productos de proveedores de Germany con precio > 10 (Join Products–Suppliers)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"{x.ProductName} — {x.CompanyName} — {x.City} — {x.ContactTitle} — ${x.UnitPrice:N2}")
            //     .ToList();

            // return View(new List<Product>());

            // var reporte = await _context.Orders
            //     .Join(_context.Customers,
            //         o => o.CustomerId,
            //         c => c.CustomerId,
            //         (o, c) => new
            //         {
            //             o.OrderId,
            //             o.OrderDate,
            //             c.CompanyName,
            //             c.Country
            //         })
            //     .OrderByDescending(x => x.OrderDate)
            //     .ThenByDescending(x => x.OrderId)
            //     .Take(8)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Los 8 pedidos más recientes (Join Orders–Customers)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"Pedido {x.OrderId} — {x.OrderDate:yyyy-MM-dd} — {x.CompanyName} — {x.Country}")
            //     .ToList();

            // return View(new List<Product>());

            // var reporte = await _context.Orders
            //     .Where(o => o.ShipVia != null)
            //     .Join(_context.Shippers,
            //         o => o.ShipVia,
            //         s => (short?)s.ShipperId,
            //         (o, s) => new
            //         {
            //             o.OrderId,
            //             o.OrderDate,
            //             Transportista = s.CompanyName,
            //             o.ShipCity
            //         })
            //     .OrderByDescending(x => x.OrderDate)
            //     .ThenByDescending(x => x.OrderId)
            //     .Take(10)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Los 10 pedidos más recientes con transportista (Join Orders–Shippers)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"Pedido {x.OrderId} — {x.OrderDate:yyyy-MM-dd} — {x.Transportista} — Destino: {x.ShipCity}")
            //     .ToList();

            // return View(new List<Product>());

            // var reporte = await _context.Orders
            //     .Join(_context.Employees,
            //         o => o.EmployeeId,
            //         e => (short?)e.EmployeeId,
            //         (o, e) => new
            //         {
            //             o.OrderId,
            //             o.OrderDate,
            //             e.FirstName,
            //             e.LastName
            //         })
            //     .OrderByDescending(x => x.OrderDate)
            //     .ThenByDescending(x => x.OrderId)
            //     .Take(7)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Primeros 7 pedidos por fecha descendente (Join Orders–Employees)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"Pedido {x.OrderId} — {x.OrderDate:yyyy-MM-dd} — {x.FirstName} {x.LastName}")
            //     .ToList();

            // return View(new List<Product>());

            // var reporte = await _context.OrderDetails
            //     .Join(_context.Products,
            //         d => d.ProductId,
            //         p => p.ProductId,
            //         (d, p) => new
            //         {
            //             d.OrderId,
            //             p.ProductName,
            //             d.Quantity,
            //             d.UnitPrice
            //         })
            //     .OrderByDescending(x => x.Quantity)
            //     .ThenBy(x => x.OrderId)
            //     .ThenBy(x => x.ProductName)
            //     .Take(8)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Las 8 líneas de pedido con más unidades (Join OrderDetails–Products)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"Pedido {x.OrderId} — {x.ProductName} — {x.Quantity} unidades — ${x.UnitPrice:N2} c/u")
            //     .ToList();

            // return View(new List<Product>());

            // var reporte = await _context.OrderDetails
            //     .Join(_context.Products,
            //         d => d.ProductId,
            //         p => p.ProductId,
            //         (d, p) => new { p.ProductId, p.ProductName, d.Quantity })
            //     .GroupBy(x => new { x.ProductId, x.ProductName })
            //     .Select(g => new
            //     {
            //         g.Key.ProductId,
            //         g.Key.ProductName,
            //         Unidades = g.Sum(x => (int)x.Quantity)
            //     })
            //     .OrderByDescending(x => x.Unidades)
            //     .ThenBy(x => x.ProductName)
            //     .Take(5)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Top 5 productos más vendidos por unidades (Join + GroupBy)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"ID {x.ProductId} — {x.ProductName} — {x.Unidades} unidades vendidas")
            //     .ToList();

            // return View(new List<Product>());

            // var reporte = await _context.Orders
            //     .Join(_context.Customers,
            //         o => o.CustomerId,
            //         c => c.CustomerId,
            //         (o, c) => new { c.CustomerId, c.CompanyName, o.OrderId })
            //     .GroupBy(x => new { x.CustomerId, x.CompanyName })
            //     .Select(g => new
            //     {
            //         g.Key.CompanyName,
            //         TotalPedidos = g.Count()
            //     })
            //     .OrderByDescending(x => x.TotalPedidos)
            //     .ThenBy(x => x.CompanyName)
            //     .Take(5)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Top 5 clientes con más pedidos (Join Orders–Customers + GroupBy)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"{x.CompanyName} — {x.TotalPedidos} pedidos")
            //     .ToList();

            // return View(new List<Product>());

            // var reporte = await _context.Products
            //     .Join(_context.Categories,
            //         p => p.CategoryId,
            //         c => (short?)c.CategoryId,
            //         (p, c) => new { p, c })
            //     .Join(_context.Suppliers,
            //         pc => pc.p.SupplierId,
            //         s => (short?)s.SupplierId,
            //         (pc, s) => new
            //         {
            //             pc.p.ProductName,
            //             pc.c.CategoryName,
            //             s.CompanyName,
            //             s.Country,
            //             pc.p.UnitPrice
            //         })
            //     .Where(x => x.CategoryName == "Seafood")
            //     .OrderBy(x => x.Country)
            //     .ThenByDescending(x => x.CompanyName)
            //     .ThenByDescending(x => x.UnitPrice)
            //     .ThenBy(x => x.ProductName)
            //     .Take(7)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Productos Seafood (Join Products–Categories–Suppliers)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"{x.ProductName} — {x.CategoryName} — {x.CompanyName} — {x.Country} — ${x.UnitPrice:N2}")
            //     .ToList();

            // return View(new List<Product>());

            // var ultimosPedidos = await _context.Orders
            //     .OrderByDescending(o => o.OrderDate)
            //     .ThenByDescending(o => o.OrderId)
            //     .Take(3)
            //     .Select(o => o.OrderId)
            //     .ToListAsync();

            // var reporte = await _context.Orders
            //     .Where(o => ultimosPedidos.Contains(o.OrderId))
            //     .Join(_context.OrderDetails,
            //         o => o.OrderId,
            //         d => d.OrderId,
            //         (o, d) => new { o.OrderId, o.OrderDate, d.ProductId, d.Quantity })
            //     .Join(_context.Products,
            //         od => od.ProductId,
            //         p => p.ProductId,
            //         (od, p) => new
            //         {
            //             od.OrderId,
            //             od.OrderDate,
            //             p.ProductName,
            //             od.Quantity
            //         })
            //     .OrderByDescending(x => x.OrderDate)
            //     .ThenByDescending(x => x.OrderId)
            //     .ThenBy(x => x.ProductName)
            //     .ToListAsync();

            // ViewBag.Pedidos = string.Join(", ", ultimosPedidos);
            // ViewBag.Lineas = reporte.Count;

            // ViewBag.TituloJoin = "Detalle de los 3 pedidos más recientes (Join Orders–OrderDetails–Products)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"Pedido {x.OrderId} — {x.OrderDate:yyyy-MM-dd} — {x.ProductName} — {x.Quantity} unidades")
            //     .ToList();

            // return View(new List<Product>());

            // var reporte = await _context.Customers
            //     .Join(_context.Orders,
            //         c => c.CustomerId,
            //         o => o.CustomerId,
            //         (c, o) => new { c.CustomerId, c.CompanyName, o.OrderId })
            //     .Join(_context.OrderDetails,
            //         co => co.OrderId,
            //         d => d.OrderId,
            //         (co, d) => new { co.CustomerId, co.CompanyName, d.Quantity })
            //     .GroupBy(x => new { x.CustomerId, x.CompanyName })
            //     .Select(g => new
            //     {
            //         g.Key.CompanyName,
            //         Unidades = g.Sum(x => (int)x.Quantity)
            //     })
            //     .OrderByDescending(x => x.Unidades)
            //     .ThenBy(x => x.CompanyName)
            //     .Take(5)
            //     .ToListAsync();

            // ViewBag.TituloJoin = "Top 5 clientes por unidades compradas (Join Customers–Orders–OrderDetails)";
            // ViewBag.ResultadoJoin = reporte
            //     .Select(x => $"{x.CompanyName} — {x.Unidades} unidades")
            //     .ToList();

            // return View(new List<Product>());

            // var productoTop = await _context.OrderDetails
            //     .Join(_context.Products,
            //         d => d.ProductId,
            //         p => p.ProductId,
            //         (d, p) => new { p.ProductId, p.ProductName, d.Quantity })
            //     .GroupBy(x => new { x.ProductId, x.ProductName })
            //     .Select(g => new
            //     {
            //         g.Key.ProductId,
            //         g.Key.ProductName,
            //         Unidades = g.Sum(x => (int)x.Quantity)
            //     })
            //     .OrderByDescending(x => x.Unidades)
            //     .ThenBy(x => x.ProductName)
            //     .FirstOrDefaultAsync();

            // if (productoTop == null)
            // {
            //     ViewBag.Producto = "Sin datos en OrderDetails";
            //     return View(new List<Product>());
            // }

            // var clientes = await _context.OrderDetails
            //     .Where(d => d.ProductId == productoTop.ProductId)
            //     .Join(_context.Orders,
            //         d => d.OrderId,
            //         o => o.OrderId,
            //         (d, o) => new { o.CustomerId, d.Quantity })
            //     .Join(_context.Customers,
            //         x => x.CustomerId,
            //         c => c.CustomerId,
            //         (x, c) => new { c.CustomerId, c.CompanyName, x.Quantity })
            //     .GroupBy(x => new { x.CustomerId, x.CompanyName })
            //     .Select(g => new
            //     {
            //         g.Key.CompanyName,
            //         Unidades = g.Sum(x => (int)x.Quantity)
            //     })
            //     .OrderByDescending(x => x.Unidades)
            //     .ThenBy(x => x.CompanyName)
            //     .Take(5)
            //     .ToListAsync();

            // var clienteTop = clientes.FirstOrDefault();

            // ViewBag.Producto = $"{productoTop.ProductName} (ID {productoTop.ProductId})";
            // ViewBag.UnidadesProducto = productoTop.Unidades;
            // ViewBag.Cliente = clienteTop?.CompanyName ?? "-";
            // ViewBag.UnidadesCliente = clienteTop?.Unidades ?? 0;

            // ViewBag.TituloJoin = $"Clientes que más compraron {productoTop.ProductName}";
            // ViewBag.ResultadoJoin = clientes
            //     .Select(x => $"{x.CompanyName} — {x.Unidades} unidades")
            //     .ToList();

            // return View(new List<Product>());

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.QuantityPerUnit.ToLower().Contains("boxes"))
            //     .Where(p => p.UnitPrice <= 30)
            //     .Where(p => p.UnitsInStock > 0)
            //     .OrderBy(p => p.Category.CategoryName)
            //     .ThenByDescending(p => p.UnitPrice)
            //     .Take(4);

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.Supplier.Country == "France")
            //     .OrderBy(p => p.ProductName)
            //     .Take(5);

            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => EF.Functions.ILike(p.Category.Description, "%fish%")
                         || EF.Functions.ILike(p.Category.Description, "%sweet%"))
                .Where(p => p.UnitPrice <= 30)
                .OrderBy(p => p.Category.CategoryName)
                .ThenBy(p => p.UnitPrice)
                .ThenBy(p => p.ProductId)
                .Skip(3)
                .Take(3);

            return View(await products.ToListAsync());
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        [Authorize(Roles = RolesApp.GestionComercial)]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId");
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "SupplierId");
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = RolesApp.GestionComercial)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();   // 1. La operación comercial se confirma primero

                TempData["SuccessMessage"] = $"Producto #{product.ProductId} registrado correctamente.";

                // 2. Si nace por debajo del límite, se envía la alerta
                if (_stockNotifier.EstaBajoLimite(product.UnitsInStock))
                    await EnviarAlertaStockAsync(product, "Registro de producto");

                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "SupplierId", product.SupplierId);
            return View(product);
        }

        // GET: Products/Edit/5
        [Authorize(Roles = RolesApp.GestionComercial)]
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "SupplierId", product.SupplierId);
            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = RolesApp.GestionComercial)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Stock anterior: sirve para notificar solo cuando el producto CRUZA el límite
                // y no en cada edición posterior (evita correos duplicados)
                var stockAnterior = await _context.Products
                    .AsNoTracking()
                    .Where(p => p.ProductId == id)
                    .Select(p => p.UnitsInStock)
                    .FirstOrDefaultAsync();

                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();   // 1. La operación comercial se confirma primero
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                TempData["SuccessMessage"] = $"Producto #{product.ProductId} actualizado correctamente.";

                // 2. Solo se notifica si antes estaba en o sobre el límite y ahora quedó debajo
                if (!_stockNotifier.EstaBajoLimite(stockAnterior) &&
                    _stockNotifier.EstaBajoLimite(product.UnitsInStock))
                    await EnviarAlertaStockAsync(product, "Actualización de producto");

                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "SupplierId", product.SupplierId);
            return View(product);
        }

        // GET: Products/Delete/5
        [Authorize(Roles = RolesApp.Administrador)]
        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [Authorize(Roles = RolesApp.Administrador)]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Envía la alerta sin afectar la operación ya guardada.
        /// Si SMTP falla, se registra el error y se muestra una advertencia.
        /// </summary>
        private async Task EnviarAlertaStockAsync(Product product, string operacion)
        {
            try
            {
                var categoria = await _context.Categories
                    .Where(c => c.CategoryId == product.CategoryId)
                    .Select(c => c.CategoryName)
                    .FirstOrDefaultAsync();

                await _stockNotifier.NotificarStockBajoAsync(
                    product, categoria, operacion, User.Identity?.Name);

                TempData["SuccessMessage"] +=
                    $" Alerta de existencias enviada por correo ({product.UnitsInStock} unidades, límite {_stockNotifier.LimiteStock}).";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "No se pudo enviar la alerta de existencias del producto {ProductId}",
                    product.ProductId);

                TempData["WarningMessage"] =
                    $"El producto #{product.ProductId} se guardó correctamente, " +
                    "pero no se pudo enviar la alerta de existencias por correo.";
            }
        }

        private bool ProductExists(short id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}
