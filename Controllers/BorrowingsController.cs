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
    public class BorrowingsController : Controller
    {
        //  ΚΡΑΤΑΜΕ ΤΟ DbContext ΓΙΑ ΤΑ DROPDOWNS
        private readonly IBorrowingService _borrowingService;
        private readonly ApplicationDbContext _context;

        public BorrowingsController(IBorrowingService borrowingService, ApplicationDbContext context)
        {
            _borrowingService = borrowingService;
            _context = context;
        }

        // GET: Borrowings 
        public async Task<IActionResult> Index(string statusFilter, string searchString, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["StatusFilter"] = statusFilter;

            //  ΧΡΗΣΙΜΟΠΟΙΟΥΜΕ ΤΟ SERVICE ΓΙΑ PAGINATION
            int pageSize = 10;
            int pageNum = pageNumber ?? 1;

            var (borrowings, totalCount) = await _borrowingService.SearchBorrowingsWithPaginationAsync(
                searchString, statusFilter, pageNum, pageSize);

            ViewData["TotalCount"] = totalCount;

            var paginatedList = new PaginatedList<Borrowing>(
                borrowings.ToList(), totalCount, pageNum, pageSize);

            return View(paginatedList);
        }

        // GET: Borrowings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var borrowing = await _borrowingService.GetBorrowingWithDetailsAsync(id.Value);
            if (borrowing == null) return NotFound();

            return View(borrowing);
        }

        // GET: Borrowings/Create 
        public async Task<IActionResult> Create()
        {
            // Μόνο διαθέσιμα αντίτυπα
            var availableCopies = await _context.BookCopies
                .Include(bc => bc.Book)
                .Where(bc => bc.IsAvailable)
                .OrderBy(bc => bc.Book.Title)
                .ThenBy(bc => bc.CopyCode)
                .Select(bc => new
                {
                    bc.Id,
                    DisplayText = $"{bc.Book.Title} - {bc.CopyCode}"
                })
                .ToListAsync();

            // Μόνο ενεργά μέλη
            var activeMembers = await _context.Members
                .Include(m => m.User)
                .Where(m => m.IsActive)
                .OrderBy(m => m.User.FullName ?? "")
                .Select(m => new
                {
                    m.Id,
                    DisplayText = $"{m.User.FullName ?? "Άγνωστο"} ({m.MemberCode})"
                })
                .ToListAsync();

            ViewData["BookCopyId"] = new SelectList(availableCopies, "Id", "DisplayText");
            ViewData["MemberId"] = new SelectList(activeMembers, "Id", "DisplayText");

            return View();
        }

        // POST: Borrowings/Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BorrowDate,ReturnDate,DueDate,BookCopyId,MemberId")] Borrowing borrowing)
        {
            // 🔥 Clear ModelState ΠΡΙΝ validation
            ModelState.Clear();

            if (borrowing.BookCopyId == 0)
                ModelState.AddModelError("BookCopyId", "Παρακαλώ επιλέξτε αντίτυπο.");

            if (borrowing.MemberId == 0)
                ModelState.AddModelError("MemberId", "Παρακαλώ επιλέξτε μέλος.");

            if (ModelState.IsValid)
            {
                try
                {
                    // Βρες το αντίτυπο
                    var bookCopy = await _context.BookCopies.FindAsync(borrowing.BookCopyId);
                    if (bookCopy == null)
                    {
                        TempData["ErrorMessage"] = "Το αντίτυπο δεν βρέθηκε.";
                        await ReloadDropdowns(borrowing.BookCopyId, borrowing.MemberId);
                        return View(borrowing);
                    }

                    // Βρες το μέλος
                    var member = await _context.Members.FindAsync(borrowing.MemberId);
                    if (member == null)
                    {
                        TempData["ErrorMessage"] = "Το μέλος δεν βρέθηκε.";
                        await ReloadDropdowns(borrowing.BookCopyId, borrowing.MemberId);
                        return View(borrowing);
                    }

                    // Έλεγχος αν το αντίτυπο είναι διαθέσιμο
                    if (!bookCopy.IsAvailable)
                    {
                        TempData["ErrorMessage"] = "Το αντίτυπο δεν είναι διαθέσιμο για δανεισμό.";
                        await ReloadDropdowns(borrowing.BookCopyId, borrowing.MemberId);
                        return View(borrowing);
                    }

                    // Ορισμός ημερομηνιών αν λείπουν
                    if (borrowing.BorrowDate == default)
                        borrowing.BorrowDate = DateTime.Now;

                    if (borrowing.DueDate == default)
                        borrowing.DueDate = DateTime.Now.AddDays(14);

                    // Αλλαγή κατάστασης αντιτύπου
                    bookCopy.IsAvailable = false;

                    //  ΧΡΗΣΙΜΟΠΟΙΟΥΜΕ ΤΟ SERVICE
                    await _borrowingService.CreateBorrowingAsync(borrowing);

                    // Αποθήκευση αλλαγών στο bookCopy
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Ο δανεισμός δημιουργήθηκε επιτυχώς!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Σφάλμα κατά τη δημιουργία: {ex.Message}";
                    await ReloadDropdowns(borrowing.BookCopyId, borrowing.MemberId);
                    return View(borrowing);
                }
            }

            await ReloadDropdowns(borrowing.BookCopyId, borrowing.MemberId);
            return View(borrowing);
        }

        // GET: Borrowings/Edit/5 - ΜΟΝΟ ΓΙΑ ΕΠΙΣΤΡΟΦΗ 
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var borrowing = await _borrowingService.GetBorrowingWithDetailsAsync(id.Value);
            if (borrowing == null) return NotFound();

            if (borrowing.ReturnDate.HasValue)
            {
                TempData["ErrorMessage"] = "Ο δανεισμός έχει ήδη επιστραφεί και δεν μπορεί να επεξεργαστεί.";
                return RedirectToAction(nameof(Index));
            }

            return View(borrowing);
        }

        // POST: Borrowings/Edit/5 - ΜΟΝΟ ΓΙΑ ΕΠΙΣΤΡΟΦΗ ΒΙΒΛΙΟΥ 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,BorrowDate,ReturnDate,DueDate,BookCopyId,MemberId")] Borrowing borrowing)
        {
            if (id != borrowing.Id) return NotFound();

            var existingBorrowing = await _borrowingService.GetBorrowingByIdAsync(id);
            if (existingBorrowing == null) return NotFound();

            if (existingBorrowing.ReturnDate.HasValue)
            {
                TempData["ErrorMessage"] = "Ο δανεισμός έχει ήδη επιστραφεί.";
                return RedirectToAction(nameof(Index));
            }

            // Μόνο το ReturnDate μπορεί να αλλάξει
            if (borrowing.ReturnDate.HasValue)
            {
                existingBorrowing.ReturnDate = borrowing.ReturnDate;

                // Αλλαγή κατάστασης αντιτύπου
                var bookCopy = await _context.BookCopies.FindAsync(existingBorrowing.BookCopyId);
                if (bookCopy != null)
                {
                    bookCopy.IsAvailable = true;
                }

                //  ΧΡΗΣΙΜΟΠΟΙΟΥΜΕ ΤΟ SERVICE
                await _borrowingService.UpdateBorrowingAsync(existingBorrowing);

                // Αποθήκευση αλλαγών στο bookCopy
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Το βιβλίο επιστράφηκε επιτυχώς.";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = "Πρέπει να ορίσετε ημερομηνία επιστροφής.";
            return View(borrowing);
        }

        // GET: Borrowings/Delete/5 
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var borrowing = await _borrowingService.GetBorrowingWithDetailsAsync(id.Value);
            if (borrowing == null) return NotFound();

            return View(borrowing);
        }

        // POST: Borrowings/Delete/5 
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var borrowing = await _borrowingService.GetBorrowingByIdAsync(id);
            if (borrowing != null)
            {
                // Αν δεν έχει επιστραφεί, κάνε το αντίτυπο διαθέσιμο
                if (!borrowing.ReturnDate.HasValue)
                {
                    var bookCopy = await _context.BookCopies.FindAsync(borrowing.BookCopyId);
                    if (bookCopy != null)
                    {
                        bookCopy.IsAvailable = true;
                        await _context.SaveChangesAsync();
                    }
                }

                //  ΧΡΗΣΙΜΟΠΟΙΟΥΜΕ ΤΟ SERVICE
                await _borrowingService.DeleteBorrowingAsync(id);
            }

            return RedirectToAction(nameof(Index));
        }

        // Βοηθητική μέθοδος για επιστροφή βιβλίου 
        public async Task<IActionResult> ReturnBook(int id)
        {
            var borrowing = await _borrowingService.GetBorrowingByIdAsync(id);
            if (borrowing == null) return NotFound();

            if (borrowing.ReturnDate.HasValue)
            {
                TempData["ErrorMessage"] = "Το βιβλίο έχει ήδη επιστραφεί.";
            }
            else
            {
                borrowing.ReturnDate = DateTime.Now;

                // Κάνε το αντίτυπο διαθέσιμο
                var bookCopy = await _context.BookCopies.FindAsync(borrowing.BookCopyId);
                if (bookCopy != null)
                {
                    bookCopy.IsAvailable = true;
                }

                //  ΧΡΗΣΙΜΟΠΟΙΟΥΜΕ ΤΟ SERVICE
                await _borrowingService.UpdateBorrowingAsync(borrowing);

                // Αποθήκευση αλλαγών
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Το βιβλίο επιστράφηκε επιτυχώς.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task ReloadDropdowns(int? bookCopyId, int? memberId)
        {
            var availableCopies = await _context.BookCopies
                .Include(bc => bc.Book)
                .Where(bc => bc.IsAvailable)
                .OrderBy(bc => bc.Book.Title)
                .ThenBy(bc => bc.CopyCode)
                .Select(bc => new
                {
                    bc.Id,
                    DisplayText = $"{bc.Book.Title} - {bc.CopyCode}"
                })
                .ToListAsync();

            var activeMembers = await _context.Members
                .Include(m => m.User)
                .Where(m => m.IsActive)
                .OrderBy(m => m.User.FullName ?? "")
                .Select(m => new
                {
                    m.Id,
                    DisplayText = $"{m.User.FullName ?? "Άγνωστο"} ({m.MemberCode})"
                })
                .ToListAsync();

            ViewData["BookCopyId"] = new SelectList(availableCopies, "Id", "DisplayText", bookCopyId);
            ViewData["MemberId"] = new SelectList(activeMembers, "Id", "DisplayText", memberId);
        }
    }
}