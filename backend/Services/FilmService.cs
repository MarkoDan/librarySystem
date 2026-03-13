using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;

namespace backend.Services
{
    public class FilmService : IFilmService
    {
        private readonly IFilmRepository _filmRepository;

        public FilmService(IFilmRepository filmRepository)
        {
            _filmRepository = filmRepository;
        }

        public async Task<PagedResult<Film>> SearchFilmAsync(FilmQueryParams query)
        {
            return await _filmRepository.SearchAsync(query);

        }

        public async Task<Film?> GetFilmByIdAsync(int id)
        {
            return await _filmRepository.GetByIdAsync(id);
        }

        public async Task<Film> AddFilmAsync(FilmCreateDTO filmDTO)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(filmDTO.Title))
                throw new ArgumentException("Film must have a title");
            if (filmDTO.TotalCopies < 0)
                throw new ArgumentException("Total copies cannot be negative");
            if (filmDTO.DurationMinutes.HasValue && filmDTO.DurationMinutes <= 0)
                throw new ArgumentException("Duration must be greater than 0");

            var film = new Film
            {
                // From Item
                Title = filmDTO.Title,
                Description = filmDTO.Description,
                Genre = filmDTO.Genre,
                CoverImageUrl = filmDTO.CoverImageUrl,
                Language = filmDTO.Language ?? "English",
                ShelfLocation = filmDTO.ShelfLocation,
                TotalCopies = filmDTO.TotalCopies,
                AvailableCopies = filmDTO.TotalCopies, // initially all copies are available

                // From Film
                Director = filmDTO.Director,
                Studio = filmDTO.Studio,
                ReleaseYear = filmDTO.ReleaseYear,
                DurationMinutes = filmDTO.DurationMinutes,
                AgeRating = filmDTO.AgeRating,
                Format = filmDTO.Format,
                Cast = filmDTO.Cast
            };

            await _filmRepository.AddAsync(film);
            await _filmRepository.SaveChangesAsync();
            return film;
        }

        public async Task<bool> UpdateFilmAsync(int id, FilmUpdateDTO updatedFilm)
        {
            var film = await _filmRepository.GetByIdAsync(id);
            if (film == null) return false;

            // From Item
            if (updatedFilm.Title != null) film.Title = updatedFilm.Title;
            if (updatedFilm.Description != null) film.Description = updatedFilm.Description;
            if (updatedFilm.CoverImageUrl != null) film.CoverImageUrl = updatedFilm.CoverImageUrl;
            if (updatedFilm.Language != null) film.Language = updatedFilm.Language;
            if (updatedFilm.ShelfLocation != null) film.ShelfLocation = updatedFilm.ShelfLocation;
            if (updatedFilm.Genre != null) film.Genre = updatedFilm.Genre;
            if (updatedFilm.TotalCopies != null)
            {
                int newTotal = updatedFilm.TotalCopies.Value;
                int borrowedCopies = film.TotalCopies - film.AvailableCopies;

                if (newTotal < borrowedCopies)
                    throw new ArgumentException($"Cannot reduce total copies below the number of currently borrowed copies ({borrowedCopies})");

                int difference = newTotal - film.TotalCopies;
                film.TotalCopies = newTotal;
                film.AvailableCopies = Math.Clamp(film.AvailableCopies + difference, 0, newTotal);
            }

            // From Film
            if (updatedFilm.Director != null) film.Director = updatedFilm.Director;
            if (updatedFilm.Studio != null) film.Studio = updatedFilm.Studio;
            if (updatedFilm.ReleaseYear != null) film.ReleaseYear = updatedFilm.ReleaseYear;
            if (updatedFilm.DurationMinutes != null)
            {
                if (updatedFilm.DurationMinutes <= 0)
                    throw new ArgumentException("Duration must be greater than 0");
                film.DurationMinutes = updatedFilm.DurationMinutes;
            }
            if (updatedFilm.AgeRating != null) film.AgeRating = updatedFilm.AgeRating;
            if (updatedFilm.Format != null) film.Format = updatedFilm.Format;
            if (updatedFilm.Cast != null) film.Cast = updatedFilm.Cast;

            _filmRepository.Update(film);
            return await _filmRepository.SaveChangesAsync();
        }

        public async Task<bool> DeleteFilmAsync(int id)
        {
            var film = await _filmRepository.GetByIdAsync(id);
            if (film == null) return false;

            _filmRepository.Delete(film);
            return await _filmRepository.SaveChangesAsync();
        }


    }
}
