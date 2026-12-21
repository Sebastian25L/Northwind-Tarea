using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Models;
using NorthwindWeb.Security;

namespace NorthwindWeb.Controllers
{
    // Requisito base del módulo (aplica a Index y Details)
    [Authorize(Roles = RolesApp.LecturaComercial)]
    public class CustomersController : Controller
    {
        private readonly NorthwindContext _context;

        public CustomersController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            //return View(await _context.Customers.ToListAsync());
            //var clientes = _context.Customers
            //.Where(c => EF.Functions.ILike(c.CompanyName, "%d'%"));

            /*
            var clientes = _context.Customers
            .OrderBy(c => c.Country)
            .ThenBy(c => c.City)
            .ThenBy(c => c.CompanyName)
            .Where(c => EF.Functions.ILike(c.ContactTitle, "%Sales%"))
            .Where(c => EF.Functions.ILike(c.Region, "%SP%"));
            */
            /*
            var clientes = _context.Customers
            .OrderBy(c => c.CustomerId)
            .Skip(10)
            .Take(10);
            */

            /*
            int pagina  = 2;
            int tamanio = 10;
            var clientes = _context.Customers
            .OrderBy(c => c.CustomerId)
            .Skip((pagina - 1) * tamanio)
            .Take(tamanio);
            */
            /*
            int pagina  = 3;
            int tamanio = 8;
            var clientes = _context.Customers
            .OrderBy(c => c.CustomerId)
            .Skip((pagina - 1) * tamanio)
            .Take(tamanio);

            return View(await clientes.ToListAsync());
            */
            /*
            var clientes = _context.Customers
            .OrderBy(c => c.CustomerId)
            .Where(c => c.Country == "Germany" || c.Country == "France")
            .Where(c => EF.Functions.ILike(c.CompanyName, "%A'%"));
            ViewBag.Total = await _context.Customers.CountAsync();
            ViewBag.Alemanes = await _context.Customers
            .Where(c => c.Country == "Germany" || c.Country == "France")
            .CountAsync();
            */
            /*
            var clientes = _context.Customers
            .Where(c => c.Country == "Germany" || c.Country == "France")
            .Where(c => EF.Functions.ILike(c.CompanyName, "%A%"))
            .OrderBy(c => c.Country)
            .OrderBy(c => c.City)
            .ThenByDescending(c => c.CompanyName)
            .Take(10);
            */
            /*
            int tamanio = 8;
            var clientes = _context.Customers
            .Where(c => EF.Functions.ILike(c.CompanyName, "A%") || EF.Functions.ILike(c.CompanyName, "B%"))
            .ThenBy(c => c.CompanyName)
            .Take(tamanio)
            .ToList();
            */

            /*
            var clientes = _context.Customers
            .Where(c => c.Country == "France" || c.Country == "UK")
            .Where(c => EF.Functions.ILike(c.ContactTitle, "%Manager%"))
            .OrderBy(c => c.ContactTitle)
            .ThenByDescending(c => c.CompanyName);
            */
            /*
            var clientes = _context.Customers
            .Where(c => c.City == "London")
            .OrderByDescending(c => c.ContactName)
            .ThenBy(c => c.CompanyName);
            */
            /*
            int pagina  = 2;
            int tamanio = 5;
            var clientes = _context.Customers
            .Where(c => c.Country == "Brazil")
            .OrderBy(c => c.City)
            .ThenByDescending(c => c.CompanyName)
            .Skip((pagina-1) * tamanio)
            .Take(tamanio);
            */
            /*
            var clientes = _context.Customers
            .Where(c => c.Country == "UK")
            .OrderBy(c => c.City)
            .ThenByDescending(c => c.CompanyName)
            .Take(5);

            ViewBag.Clientes = await _context.Customers
            .Where(c => EF.Functions.ILike(c.ContactTitle, "%Sales%"));

            return View(await _context.Customers.ToListAsync());*/     

            //17. Mostrar los 5 primeros clientes cuyo nombre de contacto contenga la letra a y cuya ciudad comience con S o L, sin distinguir mayúsculas y minúsculas. Ordenar primero por país ascendente, después por ciudad descendente y finalmente por compañía ascendente.
            //  var clientes = _context.Customers
                // .Where(c => EF.Functions.ILike(c.ContactName, "%a%"))
                // .Where(c => EF.Functions.ILike(c.City, "S%") || EF.Functions.ILike(c.City, "L%"))
                // .OrderBy(c => c.Country)
                // .ThenByDescending(c => c.City)
                // .ThenBy(c => c.CompanyName)
                // .Take(5);

                // var clientes =_context.Customer
                // .Where(c => EF.Functions.ILike(c.CompanyName, "%s") || EF.Functions.ILike(c.CompanyName, "%o"))
                // .OrderByDescending(c=> c.Country )
                // .ThenBy(c => c.City)
                // .ThenByDescending(c => c.CompanyName)
                // .Skip(1)
                // .Take(3);

                var clientes = _context.Customers
                .Where(c => EF.Functions.ILike(c.ContactTitle, "%Sales%"))
                .Where(c => EF.Functions.ILike(c.CompanyName, "%a%"))
                .Where(c => c.Country != "Germany")
                .OrderByDescending(c => c.ContactName)
                .ThenBy(c => c.CompanyName)
                .Skip(2)
                .Take(3);
    
            return View(await clientes.ToListAsync());
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // GET: Customers/Create
        [Authorize(Roles = RolesApp.GestionComercial)]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = RolesApp.GestionComercial)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customers/Edit/5
        [Authorize(Roles = RolesApp.GestionComercial)]
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        // POST: Customers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = RolesApp.GestionComercial)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            if (id != customer.CustomerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.CustomerId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Customers/Delete/5
        [Authorize(Roles = RolesApp.Administrador)]
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // POST: Customers/Delete/5
        [Authorize(Roles = RolesApp.Administrador)]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CustomerExists(string id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }
    }
}
