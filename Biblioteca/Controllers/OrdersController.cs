using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.Controllers
{
    public class OrdersController : Controller
    {
        private readonly BibliotecaContext _context;

        public OrdersController(BibliotecaContext context)
        {
            _context = context;
        }

        // GET: Orders
        public async Task<IActionResult> Index(int? customerID)
        {
            var orders = _context.Order
                .Include(o => o.Customer)
                .Include(o => o.Book)
                .AsNoTracking()
                .AsQueryable();

            if (customerID.HasValue)
            {
                orders = orders.Where(
                    o => o.CustomerID == customerID.Value);
            }

            ViewData["CustomerFilter"] = new SelectList(
                _context.Customer.OrderBy(c => c.Name),
                "CustomerID",
                "Name",
                customerID);

            return View(await orders
                .OrderByDescending(o => o.OrderDate)
                .ThenByDescending(o => o.OrderID)
                .ToListAsync());
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Order
                .Include(o => o.Customer)
                .Include(o => o.Book)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            PopulateDropDownLists();

            return View(new Order
            {
                OrderDate = DateTime.Today
            });
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CustomerID,BookID,OrderDate")]
            Order order)
        {
            ModelState.Remove(nameof(Order.Customer));
            ModelState.Remove(nameof(Order.Book));

            await ValidateOrderAsync(order);

            if (ModelState.IsValid)
            {
                _context.Order.Add(order);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            PopulateDropDownLists(
                order.CustomerID, order.BookID);

            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Order.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            PopulateDropDownLists(
                order.CustomerID, order.BookID);

            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("OrderID,CustomerID,BookID,OrderDate")]
            Order order)
        {
            if (id != order.OrderID)
            {
                return NotFound();
            }

            var existingOrder =
                await _context.Order.FindAsync(id);

            if (existingOrder == null)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(Order.Customer));
            ModelState.Remove(nameof(Order.Book));

            await ValidateOrderAsync(order);

            if (ModelState.IsValid)
            {
                existingOrder.CustomerID = order.CustomerID;
                existingOrder.BookID = order.BookID;
                existingOrder.OrderDate = order.OrderDate;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            PopulateDropDownLists(
                order.CustomerID, order.BookID);

            return View(order);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Order
                .Include(o => o.Customer)
                .Include(o => o.Book)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Order.FindAsync(id);

            if (order != null)
            {
                _context.Order.Remove(order);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropDownLists(
            int? customerID = null,
            int? bookID = null)
        {
            ViewData["CustomerID"] = new SelectList(
                _context.Customer.OrderBy(c => c.Name),
                "CustomerID",
                "Name",
                customerID);

            ViewData["BookID"] = new SelectList(
                _context.Book.OrderBy(b => b.Title),
                "ID",
                "Title",
                bookID);
        }

        private async Task ValidateOrderAsync(Order order)
        {
            if (!await _context.Customer.AnyAsync(
                c => c.CustomerID == order.CustomerID))
            {
                ModelState.AddModelError(
                    "CustomerID", "Selectați un cititor valid.");
            }

            if (!await _context.Book.AnyAsync(
                b => b.ID == order.BookID))
            {
                ModelState.AddModelError(
                    "BookID", "Selectați o carte validă.");
            }

            if (order.OrderDate == default)
            {
                ModelState.AddModelError(
                    "OrderDate", "Introduceți o dată validă.");
            }
        }
    }
}