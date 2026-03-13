using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IFilmService
    {
        Task<PagedResult<Film>> SearchFilmAsync(FilmQueryParams query);
        Task<Film?> GetFilmByIdAsync(int id);
        Task<Film> AddFilmAsync(FilmCreateDTO magazineDTO);
        Task<bool> UpdateFilmAsync(int id, FilmUpdateDTO magazineDTO);
        Task<bool> DeleteFilmAsync(int id);
    }
}
