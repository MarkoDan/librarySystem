using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IFilmRepository : IRepository<Film, int>
    {
        Task<PagedResult<Film>> SearchAsync(FilmQueryParams query);
    }
}
