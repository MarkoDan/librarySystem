using backend.Datas;
using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class FilmRepository : IFilmRepository
    {
        private readonly AppDbContext _context;
        public FilmRepository(AppDbContext context) => _context = context;

        public async Task<PagedResult<Film>> SearchAsync(FilmQueryParams query)
        {
            var filmsQuery = _context.Films.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Title))
                filmsQuery = filmsQuery.Where(f => EF.Functions.Like(f.Title, $"%{query.Title}%"));
            if (!string.IsNullOrWhiteSpace(query.Genre))
                filmsQuery = filmsQuery.Where(f => EF.Functions.Like(f.Genre, query.Genre));
            if (!string.IsNullOrWhiteSpace(query.Director))
                filmsQuery = filmsQuery.Where(f => EF.Functions.Like(f.Director, $"%{query.Director}%"));
            if (!string.IsNullOrWhiteSpace(query.Studio))
                filmsQuery = filmsQuery.Where(f => EF.Functions.Like(f.Studio, $"%{query.Studio}%"));
            if (!string.IsNullOrWhiteSpace(query.AgeRating))
                filmsQuery = filmsQuery.Where(f => EF.Functions.Like(f.AgeRating, query.AgeRating));
            if (!string.IsNullOrWhiteSpace(query.Format))
                filmsQuery = filmsQuery.Where(f => EF.Functions.Like(f.Format, query.Format));
            if (query.ReleaseYear.HasValue)
                filmsQuery = filmsQuery.Where(f => f.ReleaseYear == query.ReleaseYear);
            if (query.DurationMinutes.HasValue)
                filmsQuery = filmsQuery.Where(f => f.DurationMinutes == query.DurationMinutes);

            var total = await filmsQuery.CountAsync();
            var items = await filmsQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<Film>(items, total, query.Page, query.PageSize);
        }

        public async Task<IEnumerable<Film>> GetAllAsync() => await _context.Films.ToListAsync();
        public async Task<Film?> GetByIdAsync(int id) => await _context.Films.FindAsync(id);
        public async Task AddAsync(Film film) => await _context.Films.AddAsync(film);
        public void Update(Film film) => _context.Films.Update(film);
        public void Delete(Film film) => _context.Films.Remove(film);
        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;





    }
}
