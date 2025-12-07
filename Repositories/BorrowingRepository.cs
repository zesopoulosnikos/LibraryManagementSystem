using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public class BorrowingRepository : IBorrowingRepository
    {
        private readonly ApplicationDbContext _context;

        public BorrowingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Borrowing>> GetAllWithDetailsAsync()
        {
            return await _context.Borrowings
                .Include(b => b.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(b => b.Member)
                    .ThenInclude(m => m.User)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();
        }

        public async Task<Borrowing?> GetByIdAsync(int id)
        {
            return await _context.Borrowings.FindAsync(id);
        }

        public async Task<Borrowing?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Borrowings
                .Include(b => b.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(b => b.Member)
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddAsync(Borrowing borrowing)
        {
            await _context.Borrowings.AddAsync(borrowing);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Borrowing borrowing)
        {
            _context.Borrowings.Update(borrowing);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var borrowing = await GetByIdAsync(id);
            if (borrowing != null)
            {
                _context.Borrowings.Remove(borrowing);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Borrowings.AnyAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Borrowing>> GetActiveBorrowingsAsync()
        {
            return await _context.Borrowings
                .Where(b => b.ReturnDate == null)
                .Include(b => b.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(b => b.Member)
                    .ThenInclude(m => m.User)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Borrowing>> GetOverdueBorrowingsAsync()
        {
            return await _context.Borrowings
                .Where(b => b.ReturnDate == null && b.DueDate < DateTime.Now)
                .Include(b => b.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(b => b.Member)
                    .ThenInclude(m => m.User)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Borrowing>> GetByMemberAsync(int memberId)
        {
            return await _context.Borrowings
                .Where(b => b.MemberId == memberId)
                .Include(b => b.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Borrowing>> GetByBookCopyAsync(int bookCopyId)
        {
            return await _context.Borrowings
                .Where(b => b.BookCopyId == bookCopyId)
                .Include(b => b.Member)
                    .ThenInclude(m => m.User)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Borrowing> Items, int TotalCount)> SearchWithPaginationAsync(
            string searchTerm, string statusFilter, int pageNumber, int pageSize)
        {
            var query = _context.Borrowings
                .Include(b => b.BookCopy)
                    .ThenInclude(bc => bc.Book)
                .Include(b => b.Member)
                    .ThenInclude(m => m.User)
                .AsQueryable();

            // Φίλτρο κατάστασης
            if (!string.IsNullOrEmpty(statusFilter))
            {
                switch (statusFilter)
                {
                    case "active":
                        query = query.Where(b => b.ReturnDate == null);
                        break;
                    case "overdue":
                        query = query.Where(b => b.ReturnDate == null && b.DueDate < DateTime.Now);
                        break;
                    case "returned":
                        query = query.Where(b => b.ReturnDate != null);
                        break;
                }
            }

            // Αναζήτηση
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(b =>
                    b.Member.MemberCode.Contains(searchTerm) ||
                    b.BookCopy.CopyCode.Contains(searchTerm) ||
                    b.BookCopy.Book.Title.Contains(searchTerm) ||
                    (b.Member.User.FullName != null && b.Member.User.FullName.Contains(searchTerm)));
            }

            query = query.OrderByDescending(b => b.BorrowDate);

            var totalCount = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}