using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;

namespace LibraryManagementSystem.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public async Task<IEnumerable<Author>> GetAllAuthorsAsync()
        {
            return await _authorRepository.GetAllAsync();
        }

        public async Task<Author?> GetAuthorByIdAsync(int id)
        {
            return await _authorRepository.GetByIdAsync(id);
        }

        public async Task<Author?> GetAuthorWithBooksAsync(int id)
        {
            return await _authorRepository.GetByIdWithBooksAsync(id);
        }

        //  ΧΩΡΙΣ VALIDATIONS - όπως στα Books
        public async Task<Author> CreateAuthorAsync(Author author)
        {
            await _authorRepository.AddAsync(author);
            return author;
        }

        //  ΧΩΡΙΣ VALIDATIONS
        public async Task UpdateAuthorAsync(Author author)
        {
            await _authorRepository.UpdateAsync(author);
        }

        //  ΧΩΡΙΣ VALIDATIONS (ο controller θα ελέγξει για βιβλία)
        public async Task DeleteAuthorAsync(int id)
        {
            await _authorRepository.DeleteAsync(id);
        }

        public async Task<bool> AuthorExistsAsync(int id)
        {
            return await _authorRepository.ExistsAsync(id);
        }

        public async Task<IEnumerable<Author>> SearchAuthorsAsync(string searchTerm)
        {
            return await _authorRepository.SearchAsync(searchTerm);
        }
    }
}