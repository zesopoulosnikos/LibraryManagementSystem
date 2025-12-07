using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public interface IBookRepository
    {
        // GET ALL
        Task<IEnumerable<Book>> GetAllAsync();

        // GET BY ID
        Task<Book?> GetByIdAsync(int id);
        Task<Book?> GetByIdWithDetailsAsync(int id); // Με συγγραφέα και εκδότη

        // CREATE
        Task AddAsync(Book book);

        // UPDATE
        Task UpdateAsync(Book book);

        // DELETE
        Task DeleteAsync(int id);

        // EXISTS CHECK
        Task<bool> ExistsAsync(int id);

        // CUSTOM QUERIES
        Task<IEnumerable<Book>> GetByAuthorAsync(int authorId);
        Task<IEnumerable<Book>> GetByPublisherAsync(int publisherId);
        Task<IEnumerable<Book>> SearchAsync(string searchTerm);

        // GET WITH COPIES
        Task<Book?> GetWithCopiesAsync(int id);
    }
}