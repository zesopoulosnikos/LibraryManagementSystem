using LibraryManagementSystem.Models;
using LibraryManagementSystem.Repositories;

namespace LibraryManagementSystem.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        // GET ALL BOOKS
        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return await _bookRepository.GetAllAsync();
        }

        // GET BOOK BY ID (BASIC)
        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _bookRepository.GetByIdAsync(id);
        }

        // GET BOOK BY ID WITH DETAILS (AUTHOR, PUBLISHER)
        public async Task<Book?> GetBookWithDetailsAsync(int id)
        {
            return await _bookRepository.GetByIdWithDetailsAsync(id);
        }

        // GET BOOK WITH COPIES
        public async Task<Book?> GetBookWithCopiesAsync(int id)
        {
            return await _bookRepository.GetWithCopiesAsync(id);
        }

        // CREATE NEW BOOK - ΑΠΛΟΠΟΙΗΜΕΝΟ (ΧΩΡΙΣ VALIDATION)
        public async Task<Book> CreateBookAsync(Book book)
        {
            //  ΑΦΑΙΡΕΣΗ ΟΛΩΝ ΤΩΝ VALIDATIONS
            // Οι validations γίνονται στον Controller
            await _bookRepository.AddAsync(book);
            return book;
        }

        // UPDATE EXISTING BOOK 
        public async Task UpdateBookAsync(Book book)
        {
            //  ΑΦΑΙΡΕΣΗ ΟΛΩΝ ΤΩΝ VALIDATIONS
            await _bookRepository.UpdateAsync(book);
        }

        // DELETE BOOK BY ID 
        public async Task DeleteBookAsync(int id)
        {
            //  ΑΦΑΙΡΕΣΗ ΤΩΝ ΕΛΕΓΧΩΝ ΓΙΑ ΑΝΤΙΤΥΠΑ
            // Ο controller θα το χειριστεί αν χρειαστεί
            await _bookRepository.DeleteAsync(id);
        }

        // CHECK IF BOOK EXISTS
        public async Task<bool> BookExistsAsync(int id)
        {
            return await _bookRepository.ExistsAsync(id);
        }

        // VALIDATE BOOK DATA
        public async Task<bool> IsValidBookAsync(Book book)
        {
            // ΑπλΟ validation μόνο για βασικά πεδία
            if (string.IsNullOrWhiteSpace(book.Title))
                return false;

            if (book.PublicationYear < 1000 || book.PublicationYear > DateTime.Now.Year + 1)
                return false;

            return true;
        }

        // GET BOOKS BY AUTHOR
        public async Task<IEnumerable<Book>> GetBooksByAuthorAsync(int authorId)
        {
            return await _bookRepository.GetByAuthorAsync(authorId);
        }

        // GET BOOKS BY PUBLISHER
        public async Task<IEnumerable<Book>> GetBooksByPublisherAsync(int publisherId)
        {
            return await _bookRepository.GetByPublisherAsync(publisherId);
        }

        // SEARCH BOOKS
        public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm)
        {
            return await _bookRepository.SearchAsync(searchTerm);
        }

        // GET AVAILABLE COPIES COUNT
        public async Task<int> GetAvailableCopiesCountAsync(int bookId)
        {
            var book = await GetBookWithCopiesAsync(bookId);
            if (book == null || book.Copies == null)
                return 0;

            return book.Copies.Count(c => c.IsAvailable);
        }

        // CHECK IF BOOK HAS AVAILABLE COPIES
        public async Task<bool> HasAvailableCopiesAsync(int bookId)
        {
            var count = await GetAvailableCopiesCountAsync(bookId);
            return count > 0;
        }
    }
}