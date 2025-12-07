using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagementSystem.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly ApplicationDbContext _context;

        public BooksController(IBookService bookService, ApplicationDbContext context)
        {
            _bookService = bookService;
            _context = context;
        }

        // GET: Books
        public async Task<IActionResult> Index()
        {
            var books = await _bookService.GetAllBooksAsync();
            return View(books);
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var book = await _bookService.GetBookWithDetailsAsync(id.Value);
            if (book == null) return NotFound();
            return View(book);
        }

        // GET: Books/Create
        public async Task<IActionResult> Create()
        {
            var authors = await _context.Authors.ToListAsync();
            if (!authors.Any())
                TempData["WarningMessage"] = "⚠️ Δεν υπάρχουν διαθέσιμοι συγγραφείς. Προσθέστε πρώτα έναν συγγραφέα.";

            ViewData["AuthorId"] = new SelectList(authors, "Id", "FullName");
            ViewData["PublisherId"] = new SelectList(await _context.Publishers.ToListAsync(), "Id", "Name");
            return View();
        }

        // POST: Books/Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            //  ΚΡΙΤΙΚΗ ΑΛΛΑΓΗ: ΚΛΕΑΡ το ModelState ΠΡΙΝ την validation
            ModelState.Clear();

            if (string.IsNullOrWhiteSpace(book.Title))
            {
                ModelState.AddModelError("Title", "Ο τίτλος είναι υποχρεωτικός");
            }

            if (book.AuthorId == 0)
            {
                ModelState.AddModelError("AuthorId", "Πρέπει να επιλέξετε συγγραφέα");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _bookService.CreateBookAsync(book);
                    TempData["SuccessMessage"] = $"Το βιβλίο '{book.Title}' δημιουργήθηκε επιτυχώς!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException dbEx)
                {
                    string errorMessage = "Σφάλμα κατά την αποθήκευση.";
                    if (dbEx.InnerException?.Message.Contains("ISBN") == true)
                        errorMessage = "Το ISBN πρέπει να είναι μοναδικό.";

                    TempData["ErrorMessage"] = errorMessage;
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Σφάλμα: {ex.Message}";
                }
            }

            // Επαναφόρτωση dropdowns αν έχει error
            await ReloadDropdowns(book.AuthorId, book.PublisherId);
            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var book = await _bookService.GetBookWithDetailsAsync(id.Value);
            if (book == null) return NotFound();

            var authors = await _context.Authors.ToListAsync();
            var publishers = await _context.Publishers.ToListAsync();

            ViewData["AuthorId"] = new SelectList(authors, "Id", "FullName", book.AuthorId);
            ViewData["PublisherId"] = new SelectList(publishers, "Id", "Name", book.PublisherId);

            return View(book);
        }

        // POST: Books/Edit/5 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id) return NotFound();

            //   ΚΛΕΑΡ το ModelState
            ModelState.Clear();

            if (string.IsNullOrWhiteSpace(book.Title))
            {
                ModelState.AddModelError("Title", "Ο τίτλος είναι υποχρεωτικός");
            }

            if (book.AuthorId == 0)
            {
                ModelState.AddModelError("AuthorId", "Πρέπει να επιλέξετε συγγραφέα");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Βρες το existing book για update
                    var existingBook = await _bookService.GetBookByIdAsync(id);
                    if (existingBook == null) return NotFound();

                    // Χειροκίνητο update 
                    existingBook.Title = book.Title;
                    existingBook.ISBN = book.ISBN;
                    existingBook.Description = book.Description;
                    existingBook.Edition = book.Edition;
                    existingBook.PublicationYear = book.PublicationYear;
                    existingBook.AuthorId = book.AuthorId;
                    existingBook.PublisherId = book.PublisherId;

                    await _bookService.UpdateBookAsync(existingBook);
                    TempData["SuccessMessage"] = $"Το βιβλίο '{book.Title}' ενημερώθηκε επιτυχώς!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await BookExists(book.Id))
                        return NotFound();
                    else
                        throw;
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Σφάλμα κατά την ενημέρωση: {ex.Message}";
                }
            }

            await ReloadDropdowns(book.AuthorId, book.PublisherId);
            return View(book);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var book = await _bookService.GetBookWithDetailsAsync(id.Value);
            if (book == null) return NotFound();
            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _bookService.DeleteBookAsync(id);
                TempData["SuccessMessage"] = "Το βιβλίο διαγράφηκε επιτυχώς!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Σφάλμα κατά τη διαγραφή: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        // Βοηθητική μέθοδος για επαναφόρτωση dropdowns
        private async Task ReloadDropdowns(int? authorId = null, int? publisherId = null)
        {
            var authors = await _context.Authors.ToListAsync();
            var publishers = await _context.Publishers.ToListAsync();

            ViewData["AuthorId"] = new SelectList(authors, "Id", "FullName", authorId);
            ViewData["PublisherId"] = new SelectList(publishers, "Id", "Name", publisherId);
        }

        private async Task<bool> BookExists(int id)
        {
            return await _bookService.BookExistsAsync(id);
        }
    }
}