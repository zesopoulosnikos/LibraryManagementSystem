using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;

namespace LibraryManagementSystem.Services
{
    public class BorrowingService : IBorrowingService
    {
        private readonly IBorrowingRepository _borrowingRepository;

        public BorrowingService(IBorrowingRepository borrowingRepository)
        {
            _borrowingRepository = borrowingRepository;
        }

        public async Task<IEnumerable<Borrowing>> GetAllBorrowingsAsync()
        {
            return await _borrowingRepository.GetAllWithDetailsAsync();
        }

        public async Task<Borrowing?> GetBorrowingByIdAsync(int id)
        {
            return await _borrowingRepository.GetByIdAsync(id);
        }

        public async Task<Borrowing?> GetBorrowingWithDetailsAsync(int id)
        {
            return await _borrowingRepository.GetByIdWithDetailsAsync(id);
        }

        //  ΧΩΡΙΣ VALIDATIONS - όπως στα Books/Authors
        public async Task<Borrowing> CreateBorrowingAsync(Borrowing borrowing)
        {
            await _borrowingRepository.AddAsync(borrowing);
            return borrowing;
        }

        //  ΧΩΡΙΣ VALIDATIONS
        public async Task UpdateBorrowingAsync(Borrowing borrowing)
        {
            await _borrowingRepository.UpdateAsync(borrowing);
        }

        //  ΧΩΡΙΣ VALIDATIONS
        public async Task DeleteBorrowingAsync(int id)
        {
            await _borrowingRepository.DeleteAsync(id);
        }

        public async Task<bool> BorrowingExistsAsync(int id)
        {
            return await _borrowingRepository.ExistsAsync(id);
        }

        public async Task<IEnumerable<Borrowing>> GetActiveBorrowingsAsync()
        {
            return await _borrowingRepository.GetActiveBorrowingsAsync();
        }

        public async Task<IEnumerable<Borrowing>> GetOverdueBorrowingsAsync()
        {
            return await _borrowingRepository.GetOverdueBorrowingsAsync();
        }

        public async Task<IEnumerable<Borrowing>> GetBorrowingsByMemberAsync(int memberId)
        {
            return await _borrowingRepository.GetByMemberAsync(memberId);
        }

        public async Task<IEnumerable<Borrowing>> GetBorrowingsByBookCopyAsync(int bookCopyId)
        {
            return await _borrowingRepository.GetByBookCopyAsync(bookCopyId);
        }

        public async Task<(IEnumerable<Borrowing> Items, int TotalCount)> SearchBorrowingsWithPaginationAsync(
            string searchTerm, string statusFilter, int pageNumber, int pageSize)
        {
            return await _borrowingRepository.SearchWithPaginationAsync(
                searchTerm, statusFilter, pageNumber, pageSize);
        }

        // ΑΠΛΗ business logic (μόνο έλεγχος διαθεσιμότητας)
        public async Task<bool> IsBookCopyAvailableAsync(int bookCopyId)
        {
            var borrowings = await GetBorrowingsByBookCopyAsync(bookCopyId);
            var activeBorrowing = borrowings.FirstOrDefault(b => b.ReturnDate == null);
            return activeBorrowing == null; // Διαθέσιμο αν δεν έχει active borrowing
        }

        public async Task<bool> CanMemberBorrowAsync(int memberId)
        {
            var activeBorrowings = await GetBorrowingsByMemberAsync(memberId);
            var activeCount = activeBorrowings.Count(b => b.ReturnDate == null);
            return activeCount < 5; // Μέγιστο 5 βιβλία
        }
    }
}