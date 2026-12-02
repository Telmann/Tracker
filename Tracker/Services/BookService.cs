using Tracker.Repositories;
using Tracker.Data;
using Tracker.Models;

namespace Tracker.Services
{
    public class BookService 
    {
        private readonly BookRepository _repository;

        public BookService(BookRepository repository)
        {
            _repository = repository;
        }

        public async Task<Book?> GetBookAsync(int id, string ownerId)
        {
            var book = await _repository.FindOwnedBookAsync(id, ownerId);

            if (book is null)
            {
                return null;
            }
            return book;
        }

        public async Task<Book?> UpdateStatusAsync(
            int bookId, string ownerId, BookStatus status)
        {
            var book = await _repository.FindOwnedBookAsync(bookId, ownerId);

            if (book is null)
            {
                return null;
            }

            book.Status = status;
            await _repository.SaveChangesAsync();

            return book;
        }

        public async Task<Book?> UpdateBookAsync(
            int bookId, string ownerId, string title, string author)
        {
            var book = await _repository.FindOwnedBookAsync(bookId, ownerId);

            if (book is null)
            {
                return null;
            }

            book.Title = title;
            book.Author = author; 

            await _repository.SaveChangesAsync();

            return book;
        }

        public async Task<Book> PostBookAsync(string title, string author, string ownerId)
        {

            var book = new Book
            {
                Title = title,
                Author = author,
                OwnerId = ownerId,
            };

            _repository.CreateBookAsync(book);
            await _repository.SaveChangesAsync();

            return book;
        }

        public async Task<bool> DeleteBookAsync(
            int bookId, string ownerId)
        {
            var deletedCount = await _repository.DeleteBookByIdAsync(bookId, ownerId);
            return deletedCount > 0;
        }

        public async Task<List<Book>> GetBooksAsync(
            string ownerId, BookStatus? status, string? search, int offset, int pageSize)
        {

            var books = await _repository.FindAllOwnedBooksAsync(
                ownerId, status, search, offset, pageSize);
            return books;
        }

    }
}
