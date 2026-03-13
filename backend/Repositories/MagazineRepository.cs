using backend.Datas;
using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class MagazineRepository : IMagazineRepository
    {
        private readonly AppDbContext _context;
        public MagazineRepository(AppDbContext context) => _context = context;

        public async Task<PagedResult<Magazine>> SearchAsync(MagazineQueryParams query)
        {
            var magazinesQuery = _context.Magazines.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Title))
                magazinesQuery = magazinesQuery.Where(m => EF.Functions.Like(m.Title, $"%{query.Title}%"));
            if (!string.IsNullOrWhiteSpace(query.Genre))
                magazinesQuery = magazinesQuery.Where(m => EF.Functions.Like(m.Genre, query.Genre));
            if (!string.IsNullOrWhiteSpace(query.Publisher))
                magazinesQuery = magazinesQuery.Where(m => EF.Functions.Like(m.Publisher, $"%{query.Publisher}%"));
            if (!string.IsNullOrWhiteSpace(query.Category))
                magazinesQuery = magazinesQuery.Where(m => EF.Functions.Like(m.Category, query.Category));
            if (!string.IsNullOrWhiteSpace(query.IssueNumber))
                magazinesQuery = magazinesQuery.Where(m => EF.Functions.Like(m.IssueNumber, query.IssueNumber));
            if (query.PublishedDate.HasValue)
                magazinesQuery = magazinesQuery.Where(m => m.PublishedDate.Value.Date == query.PublishedDate.Value.Date);
            if (query.PageCount.HasValue)
                magazinesQuery = magazinesQuery.Where(m => m.PageCount == query.PageCount);

            var total = await magazinesQuery.CountAsync();
            var items = await magazinesQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Magazine>(items, total, query.Page, query.PageSize);
        }

        public async Task<IEnumerable<Magazine>> GetAllAsync() => await _context.Magazines.ToListAsync();
        public async Task<Magazine?> GetByIdAsync(int id) => await _context.Magazines.FindAsync(id);
        public async Task AddAsync(Magazine magazine) => await _context.Magazines.AddAsync(magazine);
        public void Update(Magazine magazine) => _context.Magazines.Update(magazine);
        public void Delete(Magazine magazine) => _context.Magazines.Remove(magazine);
        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;



    }
}
