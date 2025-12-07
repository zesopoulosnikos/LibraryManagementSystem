using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public interface IAuthorService
    {
        // GET ALL
        Task<IEnumerable<Author>> GetAllAuthorsAsync();

        // GET BY ID
        Task<Author?> GetAuthorByIdAsync(int id);
        Task<Author?> GetAuthorWithBooksAsync(int id);

        // CREATE/UPDATE/DELETE
        Task<Author> CreateAuthorAsync(Author author);
        Task UpdateAuthorAsync(Author author);
        Task DeleteAuthorAsync(int id);

        // VALIDATION
        Task<bool> AuthorExistsAsync(int id);

        // SEARCH
        Task<IEnumerable<Author>> SearchAuthorsAsync(string searchTerm);
    }
}