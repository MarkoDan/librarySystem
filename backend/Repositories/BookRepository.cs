using backend.Datas;
using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;


namespace backend.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;
        public BookRepository(AppDbContext context) => _context = context;

        public async Task<PagedResult<Book>> SearchAsync(BookQueryParams query)
        {
            var booksQuery = _context.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Title))
                booksQuery = booksQuery.Where(b => EF.Functions.Like(b.Title, $"%{query.Title}%"));

            if (!string.IsNullOrWhiteSpace(query.Genre))
                booksQuery = booksQuery.Where(b => EF.Functions.Like(b.Genre, query.Genre));

            if (!string.IsNullOrWhiteSpace(query.Isbn))
                booksQuery = booksQuery.Where(b => b.ISBN == query.Isbn);

            if (query.Year.HasValue)
                booksQuery = booksQuery.Where(b => b.PublishedYear == query.Year);

            if (!string.IsNullOrWhiteSpace(query.Author))
                booksQuery = booksQuery.Where(b => EF.Functions.Like(b.Author, $"%{query.Author}%"));

            if (query.PageCount.HasValue)
                booksQuery = booksQuery.Where(b => b.PageCount == query.PageCount);

            var total = await booksQuery.CountAsync();

            var items = await booksQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Book>(items, total, query.Page, query.PageSize);
        }
        public async Task<IEnumerable<Book>> GetAllAsync() => await _context.Books.ToListAsync();
        public async Task<Book?> GetByIdAsync(int id) => await _context.Books.FindAsync(id);
        public async Task AddAsync(Book book) => await _context.Books.AddAsync(book);
        public void Update(Book book) => _context.Books.Update(book);
        public void Delete(Book book) => _context.Books.Remove(book);
        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;

    }
}

