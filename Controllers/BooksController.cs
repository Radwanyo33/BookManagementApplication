using BookManagementApplication.Models;
//using BookManagementApplication.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamWeek1.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Books
        public async Task<IActionResult> Index()
        {
            try
            {
                return View(await _context.Books.ToListAsync());
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Could not load books.";
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home");
            }
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var book = await _context.Books.FirstOrDefaultAsync(m => m.Id == id);
                if (book == null) return NotFound();

                return View(book);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error fetching book details.";
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home");
            }
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Add(book);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateException dbEx)
            {
                TempData["ErrorMessage"] = "Database error while creating book.";
                Console.WriteLine(dbEx);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unexpected error while creating book.";
                Console.WriteLine(ex);
            }
            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var book = await _context.Books.FindAsync(id);
                if (book == null) return NotFound();

                return View(book);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading book for edit.";
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id) return NotFound();

            try
            {
                if (ModelState.IsValid)
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (DbUpdateException dbEx)
            {
                TempData["ErrorMessage"] = "Database error while editing book.";
                Console.WriteLine(dbEx);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unexpected error while editing book.";
                Console.WriteLine(ex);
            }
            return View(book);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var book = await _context.Books.FirstOrDefaultAsync(m => m.Id == id);
                if (book == null) return NotFound();

                return View(book);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading book for delete.";
                Console.WriteLine(ex);
                return RedirectToAction("Error", "Home");
            }
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var book = await _context.Books.FindAsync(id);
                if (book != null)
                {
                    _context.Books.Remove(book);
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException dbEx)
            {
                TempData["ErrorMessage"] = "Database error while deleting book.";
                Console.WriteLine(dbEx);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unexpected error while deleting book.";
                Console.WriteLine(ex);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
