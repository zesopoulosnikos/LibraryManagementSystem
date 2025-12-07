using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagementSystem.Controllers
{
    [Authorize]
    public class AuthorsController : Controller
    {
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        // GET: Authors
        public async Task<IActionResult> Index()
        {
            var authors = await _authorService.GetAllAuthorsAsync();
            return View(authors);
        }

        // GET: Authors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var author = await _authorService.GetAuthorWithBooksAsync(id.Value);
            if (author == null) return NotFound();

            return View(author);
        }

        // GET: Authors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Authors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Author author)
        {
            //  ΚΛΕΑΡ ModelState ΠΡΙΝ validation 
            ModelState.Clear();

            if (string.IsNullOrWhiteSpace(author.FirstName))
                ModelState.AddModelError("FirstName", "Το όνομα είναι υποχρεωτικό");

            if (string.IsNullOrWhiteSpace(author.LastName))
                ModelState.AddModelError("LastName", "Το επίθετο είναι υποχρεωτικό");

            if (ModelState.IsValid)
            {
                try
                {
                    await _authorService.CreateAuthorAsync(author);
                    TempData["SuccessMessage"] = $"Ο συγγραφέας '{author.FullName}' δημιουργήθηκε επιτυχώς!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Σφάλμα: {ex.Message}";
                }
            }

            return View(author);
        }

        // GET: Authors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var author = await _authorService.GetAuthorByIdAsync(id.Value);
            if (author == null) return NotFound();

            return View(author);
        }

        // POST: Authors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Author author)
        {
            if (id != author.Id) return NotFound();

            //  ΚΛΕΑΡ ModelState
            ModelState.Clear();

            if (string.IsNullOrWhiteSpace(author.FirstName))
                ModelState.AddModelError("FirstName", "Το όνομα είναι υποχρεωτικό");

            if (string.IsNullOrWhiteSpace(author.LastName))
                ModelState.AddModelError("LastName", "Το επίθετο είναι υποχρεωτικό");

            if (ModelState.IsValid)
            {
                try
                {
                    // Βρες το existing author για update
                    var existingAuthor = await _authorService.GetAuthorByIdAsync(id);
                    if (existingAuthor == null) return NotFound();

                    // Χειροκίνητο update
                    existingAuthor.FirstName = author.FirstName;
                    existingAuthor.LastName = author.LastName;
                    existingAuthor.Biography = author.Biography;

                    await _authorService.UpdateAuthorAsync(existingAuthor);
                    TempData["SuccessMessage"] = $"Ο συγγραφέας '{author.FullName}' ενημερώθηκε επιτυχώς!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await AuthorExists(author.Id))
                        return NotFound();
                    else
                        throw;
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Σφάλμα κατά την ενημέρωση: {ex.Message}";
                }
            }

            return View(author);
        }

        // GET: Authors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var author = await _authorService.GetAuthorWithBooksAsync(id.Value);
            if (author == null) return NotFound();

            return View(author);
        }

        // POST: Authors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var author = await _authorService.GetAuthorWithBooksAsync(id);

                // Έλεγχος αν έχει βιβλία (business logic στον controller)
                if (author != null && author.Books != null && author.Books.Any())
                {
                    TempData["ErrorMessage"] =
                        "Δεν μπορείτε να διαγράψετε συγγραφέα που έχει βιβλία. " +
                        "Διαγράψτε πρώτα τα βιβλία ή μεταφέρετέ τα σε άλλο συγγραφέα.";
                    return RedirectToAction(nameof(Index));
                }

                await _authorService.DeleteAuthorAsync(id);
                TempData["SuccessMessage"] = "Ο συγγραφέας διαγράφηκε επιτυχώς!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Σφάλμα κατά τη διαγραφή: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> AuthorExists(int id)
        {
            return await _authorService.AuthorExistsAsync(id);
        }
    }
}