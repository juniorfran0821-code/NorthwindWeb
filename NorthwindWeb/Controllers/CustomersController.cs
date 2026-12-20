using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Models;

namespace NorthwindWeb.Controllers
{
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
           // return View(await _context.Customers.ToListAsync());

           //var clientes = _context.Customers
           //.Where(c => EF.Functions.Like(c.CompanyName, "%d'%"));
           
           //var clientes = _context.Customers
            //   .OrderBy(c => c.Country)
            //   .ThenBy(c => c.City)
            //   .ThenBy(c => c.CompanyName);

            //var clientes = _context.Customers
            //.Where(c => EF.Functions.ILike(c.ContactTitle, "%sales%") && EF.Functions.ILike(c.Region, "%SP%"))
            //    .OrderBy(c => c.Country)
            //    .OrderBy(c => c.City)
            //    .ThenBy(c => c.CompanyName);

             //var clientes = _context.Customers.
             //OrderBy(c => c.CustomerId).
             //Skip(10).Take(10);

             //int pagina=2;
             //int tamanio=10;  

             //var clientes = _context.Customers.
             //   OrderBy(c => c.CustomerId).
             //   Skip((pagina-1)*tamanio).
             //   Take(tamanio);

            //  int pagina=3;
            //  int tamanio=8;  

            //  var clientes = _context.Customers
            //     .OrderBy(c => c.CustomerId)
            //     .Skip((pagina - 1) * tamanio)
            //     .Take(tamanio);

            // ViewBag.Total = await _context.Customers.CountAsync();

            // ViewBag.TotalGermany = await _context.Customers
            //     .Where(c => c.Country == "Germany")
            //     .CountAsync();

            // var clientes = _context.Customers
            //     .Where(c => c.Country == "Germany" || c.Country == "France")
            //     .Where(c => c.CompanyName.StartsWith("A"));
            
            // int pagina=2;
            // int tamanio=5;  
            // var clientes = _context.Customers
            //     .Where(c => c.Country == "France").
            //     OrderByDescending(c => c.CompanyName).
            //     Skip((pagina - 1) * tamanio).
            //     Take(tamanio);
            //return View(await _context.Customers.ToListAsync());
            
            // int pagina=2;
            // int tamanio=10; 
            // var clientes = _context.Customers
            //      .Where(c => c.Country == "Germany" || c.Country == "France")
            //      .Where(c => c.CompanyName.StartsWith("A"))
            //      .OrderBy(c => c.Country)
            //      .ThenBy(c => c.City)
            //      .ThenByDescending(c => c.CompanyName)
            //         .Skip((pagina - 1) * tamanio)
            //         .Take(tamanio);  

            // var clientes = _context.Customers.
            //     Where(c => c.CompanyName.StartsWith("A") || c.CompanyName.StartsWith("B")).
            //     OrderByDescending(c => c.Country).
            //     ThenBy(c => c.CompanyName)
            //     .Take(8);

            // var clientes = _context.Customers.
            // Where(c=> (c.Country == "France" || c.Country == "UK")
            // && c.ContactTitle.Contains("Manager"))
            // .OrderBy(c => c.ContactTitle)
            // .ThenByDescending(c => c.CompanyName);    +

            // var clientes = _context.Customers
            // .Where(c => c.City == "London")
            // .OrderByDescending(c => c.ContactTitle)
            // .ThenBy( c=> c.CompanyName);

            int pagina = 2;
            int tamanio = 5;

            var clientes = _context.Customers
            .Where(c => c.Country == "Brazil")
            .OrderBy(c => c.City)
            .ThenByDescending(c => c.CompanyName)
            .Skip((pagina - 1)* tamanio)
            .Take(tamanio);

            return View(await clientes.ToListAsync());

            // ViewBag.ExisteSales = _context.Customers
            // .Any(c => c.Country == "UK" && c.ContactTitle.Contains("Sales"));
            // var clientes = _context.Customers
            // .Where(c => c.Country == "UK")
            // .OrderBy(c => c.City)
            // .ThenByDescending(c => c.CompanyName)
            // .Take(5);

            //return View(clientes);
           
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
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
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
