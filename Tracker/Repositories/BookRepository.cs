using Microsoft.EntityFrameworkCore;
using Tracker.Data;
using Tracker.Models;

namespace Tracker.Repositories
{
    public class BookRepository
    {
        private readonly BooksDbContext _dbContext;

        public BookRepository(BooksDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<Book?> FindOwnedBookAsync(int bookId, string ownerId)
        {
            return _dbContext.Books.FirstOrDefaultAsync(book =>
            book.Id == bookId && book.OwnerId == ownerId);
        }

        public void CreateBookAsync(Book book)
        {
            _dbContext.Books.Add(book);
        }
        public Task<int> DeleteBookByIdAsync(int bookId, string ownerId)
        {
            return _dbContext.Books
            .Where(book =>
            book.Id == bookId &&
            book.OwnerId == ownerId)
            .ExecuteDeleteAsync();
        }

        public Task<List<Book>> FindAllOwnedBooksAsync(
            string ownerId, BookStatus? status, string? search, int offset, int pageSize)
        {
            var query = _dbContext.Books.Where(book => book.OwnerId == ownerId);

            if (status.HasValue)
            {
                query = query
                .Where(book => book.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim()
                .Replace("!", "!!")
                .Replace("%", "!%")
                .Replace("_", "!_");

                var pattern = $"%{term}%";

                query = query.Where(book =>
                    EF.Functions.ILike(book.Title, pattern, "!") ||
                    EF.Functions.ILike(book.Author, pattern, "!"));
            }

            var books =  query
                .OrderBy(book => book.Id)
                .Skip(offset)
                .Take(pageSize)
                .ToListAsync();

            return books;
        }

        public Task SaveChangesAsync() => _dbContext.SaveChangesAsync();
    }
}
