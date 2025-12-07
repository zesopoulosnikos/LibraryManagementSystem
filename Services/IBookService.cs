using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public interface IBookService
    {
        // GET ALL
        Task<IEnumerable<Book>> GetAllBooksAsync();

        // GET BY ID
        Task<Book?> GetBookByIdAsync(int id);
        Task<Book?> GetBookWithDetailsAsync(int id);
        Task<Book?> GetBookWithCopiesAsync(int id);

        // CREATE
        Task<Book> CreateBookAsync(Book book);

        // UPDATE
        Task UpdateBookAsync(Book book);

        // DELETE
        Task DeleteBookAsync(int id);

        // VALIDATION
        Task<bool> BookExistsAsync(int id);
        Task<bool> IsValidBookAsync(Book book);

        // CUSTOM OPERATIONS
        Task<IEnumerable<Book>> GetBooksByAuthorAsync(int authorId);
        Task<IEnumerable<Book>> GetBooksByPublisherAsync(int publisherId);
        Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm);

        // BUSINESS LOGIC
        Task<int> GetAvailableCopiesCountAsync(int bookId);
        Task<bool> HasAvailableCopiesAsync(int bookId);
    }
}