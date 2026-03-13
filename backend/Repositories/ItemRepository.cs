using backend.Datas;
using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private readonly AppDbContext _context;
        public ItemRepository(AppDbContext context) => _context = context;

        public async Task<PagedResult<Item>> SearchAsync(ItemQueryParams query)
        {
            var itemsQuery = _context.Items.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Title))
                itemsQuery = itemsQuery.Where(i => EF.Functions.Like(i.Title, $"%{query.Title}%"));
            if (!string.IsNullOrWhiteSpace(query.Genre))
                itemsQuery = itemsQuery.Where(i => EF.Functions.Like(i.Genre, query.Genre));
            if (!string.IsNullOrWhiteSpace(query.ItemType))
                itemsQuery = itemsQuery.Where(i => EF.Property<string>(i, "ItemType").ToLower() == query.ItemType.ToLower());

            var total = await itemsQuery.CountAsync();
            var items = await itemsQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Item>(items, total, query.Page, query.PageSize);
        }

        public async Task<Item?> GetByIdAsync(int id) => await _context.Items.FindAsync(id);

        public async Task<IEnumerable<Item>> GetAllAsync() =>
       await _context.Items.ToListAsync();

        public async Task AddAsync(Item item) =>
            await _context.Items.AddAsync(item);

        public void Update(Item item) =>
            _context.Items.Update(item);

        public void Delete(Item item) =>
            _context.Items.Remove(item);

        public async Task<bool> SaveChangesAsync() =>
            await _context.SaveChangesAsync() > 0;

    }
}
