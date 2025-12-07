using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext _context;

        public BookRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL BOOKS WITH AUTHOR AND PUBLISHER
        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        // GET BOOK BY ID (BASIC)
        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books.FindAsync(id);
        }

        // GET BOOK BY ID WITH DETAILS (AUTHOR, PUBLISHER)
        public async Task<Book?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        // GET BOOK WITH COPIES
        public async Task<Book?> GetWithCopiesAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.Copies)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        // ADD NEW BOOK
        public async Task AddAsync(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
        }

        // UPDATE EXISTING BOOK
        public async Task UpdateAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        // DELETE BOOK BY ID
        public async Task DeleteAsync(int id)
        {
            var book = await GetByIdAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }

        // CHECK IF BOOK EXISTS
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Books.AnyAsync(b => b.Id == id);
        }

        // GET BOOKS BY AUTHOR
        public async Task<IEnumerable<Book>> GetByAuthorAsync(int authorId)
        {
            return await _context.Books
                .Where(b => b.AuthorId == authorId)
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        // GET BOOKS BY PUBLISHER
        public async Task<IEnumerable<Book>> GetByPublisherAsync(int publisherId)
        {
            return await _context.Books
                .Where(b => b.PublisherId == publisherId)
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        // SEARCH BOOKS BY TITLE, ISBN, OR DESCRIPTION
        public async Task<IEnumerable<Book>> SearchAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllAsync();

            return await _context.Books
                .Where(b => b.Title.Contains(searchTerm) ||
                           (b.ISBN != null && b.ISBN.Contains(searchTerm)) ||
                           (b.Description != null && b.Description.Contains(searchTerm)))
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }
    }
}