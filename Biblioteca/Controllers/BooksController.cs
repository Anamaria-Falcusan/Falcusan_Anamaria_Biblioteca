using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Data;
using Biblioteca.Models;
using System.Diagnostics;

namespace Biblioteca.Controllers
{
    public class BooksController : Controller
    {
        private readonly BibliotecaContext _context;
        private readonly ILogger<BooksController> _logger;

        public BooksController(
            BibliotecaContext context,
            ILogger<BooksController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Books
        public async Task<IActionResult> Index(
            string? sortOrder,
            string? currentFilter,
            string? searchString,
            int? pageNumber,
            int? genreID)
        {
            sortOrder ??= "price_desc";

            ViewData["CurrentSort"] = sortOrder;

            ViewData["TitleSortParm"] =
                sortOrder == "title" ? "title_desc" : "title";

            ViewData["PriceSortParm"] =
                sortOrder == "price" ? "price_desc" : "price";

            ViewData["AuthorSortParm"] =
                sortOrder == "author" ? "author_desc" : "author";

            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentGenre"] = genreID;
            ViewData["CurrentGenreID"] = genreID;

            var genres = new SelectList(
                await _context.Genre
                    .AsNoTracking()
                    .OrderBy(g => g.Name)
                    .ToListAsync(),
                "ID",
                "Name",
                genreID);

            ViewData["Genres"] = genres;
            ViewData["GenreID"] = genres;

            var books = _context.Book
                .AsNoTracking()
                .AsQueryable();

            // Cautare dupa titlu
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                books = books.Where(
                    b => b.Title.Contains(searchString));
            }

            // V3 - Filtrare dupa gen
            if (genreID.HasValue && genreID.Value > 0)
            {
                books = books.Where(
                    b => b.GenreID == genreID.Value);
            }

            // Sortare
            var sortedBooks = sortOrder switch
            {
                "title" => books
                    .OrderBy(b => b.Title),

                "title_desc" => books
                    .OrderByDescending(b => b.Title),

                "price" => books
                    .OrderBy(b => b.Price),

                "price_desc" => books
                    .OrderByDescending(b => b.Price),

                "author" => books
                    .OrderBy(b => b.Author!.LastName)
                    .ThenBy(b => b.Author!.FirstName),

                "author_desc" => books
                    .OrderByDescending(b => b.Author!.LastName)
                    .ThenByDescending(b => b.Author!.FirstName),

                _ => books
                    .OrderByDescending(b => b.Price)
            };

            var rows = sortedBooks
                .ThenBy(b => b.ID)
                .Select(b => new BookListItem(
                    b.ID,
                    b.Title,
                    b.Author != null
                        ? b.Author.FirstName + " " + b.Author.LastName
                        : "",
                    b.Genre != null
                        ? b.Genre.Name
                        : "",
                    b.Price,
                    b.Orders.Count));

            // V1 - 4 carti pe pagina
            const int pageSize = 4;

            return View(
                await PaginatedList<BookListItem>.CreateAsync(
                    rows,
                    pageNumber ?? 1,
                    pageSize));
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .Include(b => b.Orders)
                    .ThenInclude(o => o.Customer)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            PopulateDropDownLists();

            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Title,Year,Price,Description,AuthorID,GenreID")]
            Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Add(book);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            PopulateDropDownLists(
                book.AuthorID,
                book.GenreID);

            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book.FindAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            PopulateDropDownLists(
                book.AuthorID,
                book.GenreID);

            return View(book);
        }

        // POST: Books/Edit/5
        // Protectie impotriva Overposting
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ID,Title,Year,Price,Description,AuthorID,GenreID")]
            Book book)
        {
            if (id != book.ID)
            {
                return NotFound();
            }

            var existingBook = await _context.Book.FindAsync(id);

            if (existingBook == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                existingBook.Title = book.Title;
                existingBook.Year = book.Year;
                existingBook.Price = book.Price;
                existingBook.Description = book.Description;
                existingBook.AuthorID = book.AuthorID;
                existingBook.GenreID = book.GenreID;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            PopulateDropDownLists(
                book.AuthorID,
                book.GenreID);

            return View(book);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Book.FindAsync(id);

            if (book != null)
            {
                _context.Book.Remove(book);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropDownLists(
            int? authorID = null,
            int? genreID = null)
        {
            ViewData["AuthorID"] = new SelectList(
                _context.Author.OrderBy(a => a.LastName),
                "ID",
                "FullName",
                authorID);

            ViewData["GenreID"] = new SelectList(
                _context.Genre.OrderBy(g => g.Name),
                "ID",
                "Name",
                genreID);
        }

        private bool BookExists(int id)
        {
            return _context.Book.Any(e => e.ID == id);
        }
    }
}