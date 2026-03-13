using backend.Datas;
using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class GameRepository : IGameRepository
    {
        private readonly AppDbContext _context;

        public GameRepository(AppDbContext context)
        {
            _context = context;

        }

        public async Task<PagedResult<Game>> SearchAsync(GameQueryParams query)
        {
            var gamesQuery = _context.Games.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Title))
                gamesQuery = gamesQuery.Where(g => EF.Functions.Like(g.Title, $"%{query.Title}%"));

            if (!string.IsNullOrWhiteSpace(query.Platform))
                gamesQuery = gamesQuery.Where(g => EF.Functions.Like(g.Platform, query.Platform));

            if (!string.IsNullOrWhiteSpace(query.Developer))
                gamesQuery = gamesQuery.Where(g => EF.Functions.Like(g.Developer, $"%{query.Developer}%"));

            if (!string.IsNullOrWhiteSpace(query.AgeRating))
                gamesQuery = gamesQuery.Where(g => g.AgeRating == query.AgeRating);

            if (query.MinPlayers.HasValue)
                gamesQuery = gamesQuery.Where(g => g.MinPlayers >= query.MinPlayers);

            if (query.MaxPlayers.HasValue)
                gamesQuery = gamesQuery.Where(g => g.MaxPlayers <= query.MaxPlayers);

            if (query.ReleaseYear.HasValue)
                gamesQuery = gamesQuery.Where(g => g.ReleaseYear == query.ReleaseYear);

            var total = await gamesQuery.CountAsync();
            var items = await gamesQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Game>(items, total, query.Page, query.PageSize);

        }

        public async Task<IEnumerable<Game>> GetAllAsync() => await _context.Games.ToListAsync();
        public async Task<Game?> GetByIdAsync(int id) => await _context.Games.FindAsync(id);
        public async Task AddAsync(Game game) => await _context.Games.AddAsync(game);
        public void Update(Game game) => _context.Games.Update(game);
        public void Delete(Game game) => _context.Games.Remove(game);
        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;


    }
}
