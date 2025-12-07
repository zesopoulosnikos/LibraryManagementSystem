using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public interface IBorrowingRepository
    {
        // GET ALL WITH DETAILS
        Task<IEnumerable<Borrowing>> GetAllWithDetailsAsync();

        // GET BY ID
        Task<Borrowing?> GetByIdAsync(int id);
        Task<Borrowing?> GetByIdWithDetailsAsync(int id);

        // CREATE/UPDATE/DELETE
        Task AddAsync(Borrowing borrowing);
        Task UpdateAsync(Borrowing borrowing);
        Task DeleteAsync(int id);

        // EXISTS CHECK
        Task<bool> ExistsAsync(int id);

        // CUSTOM QUERIES
        Task<IEnumerable<Borrowing>> GetActiveBorrowingsAsync();
        Task<IEnumerable<Borrowing>> GetOverdueBorrowingsAsync();
        Task<IEnumerable<Borrowing>> GetByMemberAsync(int memberId);
        Task<IEnumerable<Borrowing>> GetByBookCopyAsync(int bookCopyId);

        // SEARCH WITH PAGINATION
        Task<(IEnumerable<Borrowing> Items, int TotalCount)> SearchWithPaginationAsync(
            string searchTerm, string statusFilter, int pageNumber, int pageSize);
    }
}