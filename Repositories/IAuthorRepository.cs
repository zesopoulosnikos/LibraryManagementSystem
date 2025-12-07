using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public interface IAuthorRepository
    {
        // GET ALL
        Task<IEnumerable<Author>> GetAllAsync();

        // GET BY ID
        Task<Author?> GetByIdAsync(int id);
        Task<Author?> GetByIdWithBooksAsync(int id);

        // CREATE/UPDATE/DELETE
        Task AddAsync(Author author);
        Task UpdateAsync(Author author);
        Task DeleteAsync(int id);

        // EXISTS CHECK
        Task<bool> ExistsAsync(int id);

        // SEARCH
        Task<IEnumerable<Author>> SearchAsync(string searchTerm);
    }
}