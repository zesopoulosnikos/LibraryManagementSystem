using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public interface IBorrowingService
    {
        // GET ALL
        Task<IEnumerable<Borrowing>> GetAllBorrowingsAsync();

        // GET BY ID
        Task<Borrowing?> GetBorrowingByIdAsync(int id);
        Task<Borrowing?> GetBorrowingWithDetailsAsync(int id);

        // CREATE/UPDATE/DELETE
        Task<Borrowing> CreateBorrowingAsync(Borrowing borrowing);
        Task UpdateBorrowingAsync(Borrowing borrowing);
        Task DeleteBorrowingAsync(int id);

        // VALIDATION
        Task<bool> BorrowingExistsAsync(int id);

        // CUSTOM OPERATIONS
        Task<IEnumerable<Borrowing>> GetActiveBorrowingsAsync();
        Task<IEnumerable<Borrowing>> GetOverdueBorrowingsAsync();
        Task<IEnumerable<Borrowing>> GetBorrowingsByMemberAsync(int memberId);
        Task<IEnumerable<Borrowing>> GetBorrowingsByBookCopyAsync(int bookCopyId);

        // PAGINATION & SEARCH
        Task<(IEnumerable<Borrowing> Items, int TotalCount)> SearchBorrowingsWithPaginationAsync(
            string searchTerm, string statusFilter, int pageNumber, int pageSize);

        // BUSINESS LOGIC (ΑΠΛΗ - Ο controller θα κάνει τα περισσότερα)
        Task<bool> IsBookCopyAvailableAsync(int bookCopyId);
        Task<bool> CanMemberBorrowAsync(int memberId);
    }
}