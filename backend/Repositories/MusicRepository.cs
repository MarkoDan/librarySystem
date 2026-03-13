using backend.Datas;
using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class MusicRepository : IMusicRepository
    {
        private readonly AppDbContext _context;
        public MusicRepository(AppDbContext context) => _context = context;

        public async Task<PagedResult<Music>> SearchAsync(MusicQueryParams query)
        {
            var musicQuery = _context.Musics.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Title))
                musicQuery = musicQuery.Where(m => EF.Functions.Like(m.Title, $"%{query.Title}%"));
            if (!string.IsNullOrWhiteSpace(query.Genre))
                musicQuery = musicQuery.Where(m => EF.Functions.Like(m.Genre, query.Genre));
            if (!string.IsNullOrWhiteSpace(query.Artist))
                musicQuery = musicQuery.Where(m => EF.Functions.Like(m.Artist, $"%{query.Artist}%"));
            if (!string.IsNullOrWhiteSpace(query.Album))
                musicQuery = musicQuery.Where(m => EF.Functions.Like(m.Album, $"%{query.Album}%"));
            if (!string.IsNullOrWhiteSpace(query.Format))
                musicQuery = musicQuery.Where(m => EF.Functions.Like(m.Format, query.Format));
            if (!string.IsNullOrWhiteSpace(query.Label))
                musicQuery = musicQuery.Where(m => EF.Functions.Like(m.Label, $"%{query.Label}%"));
            if (query.ReleaseYear.HasValue)
                musicQuery = musicQuery.Where(m => m.ReleaseYear == query.ReleaseYear);
            if (query.TrackCount.HasValue)
                musicQuery = musicQuery.Where(m => m.TrackCount == query.TrackCount);
            if (query.DurationMinutes.HasValue)
                musicQuery = musicQuery.Where(m => m.DurationMinutes == query.DurationMinutes);

            var total = await musicQuery.CountAsync();
            var items = await musicQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Music>(items, total, query.Page, query.PageSize);
        }

        public async Task<IEnumerable<Music>> GetAllAsync() => await _context.Musics.ToListAsync();
        public async Task<Music?> GetByIdAsync(int id) => await _context.Musics.FindAsync(id);
        public async Task AddAsync(Music music) => await _context.Musics.AddAsync(music);
        public void Update(Music music) => _context.Musics.Update(music);
        public void Delete(Music music) => _context.Musics.Remove(music);
        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;
    }
}