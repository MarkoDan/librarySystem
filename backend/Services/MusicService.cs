using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;

namespace backend.Services
{
    public class MusicService : IMusicService
    {
        private readonly IMusicRepository _musicRepository;

        public MusicService(IMusicRepository musicRepository)
        {
            _musicRepository = musicRepository;
        }

        public async Task<PagedResult<Music>> SearchMusicsAsync(MusicQueryParams query)
        {
            return await _musicRepository.SearchAsync(query);
        }

        public async Task<Music?> GetMusicByIdAsync(int id)
        {
            return await _musicRepository.GetByIdAsync(id);
        }

        public async Task<Music> AddMusicAsync(MusicCreateDTO musicDTO)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(musicDTO.Title))
                throw new ArgumentException("Music must have a title");
            if (musicDTO.TotalCopies < 0)
                throw new ArgumentException("Total copies cannot be negative");
            if (musicDTO.TrackCount.HasValue && musicDTO.TrackCount <= 0)
                throw new ArgumentException("Track count must be greater than 0");
            if (musicDTO.DurationMinutes.HasValue && musicDTO.DurationMinutes <= 0)
                throw new ArgumentException("Duration must be greater than 0");

            var music = new Music
            {
                // From Item
                Title = musicDTO.Title,
                Description = musicDTO.Description,
                Genre = musicDTO.Genre,
                CoverImageUrl = musicDTO.CoverImageUrl,
                Language = musicDTO.Language ?? "English",
                ShelfLocation = musicDTO.ShelfLocation,
                TotalCopies = musicDTO.TotalCopies,
                AvailableCopies = musicDTO.TotalCopies, // initially all copies are available

                // From Music
                Artist = musicDTO.Artist,
                Album = musicDTO.Album,
                ReleaseYear = musicDTO.ReleaseYear,
                TrackCount = musicDTO.TrackCount,
                Format = musicDTO.Format,
                Label = musicDTO.Label,
                DurationMinutes = musicDTO.DurationMinutes
            };

            await _musicRepository.AddAsync(music);
            await _musicRepository.SaveChangesAsync();
            return music;
        }

        public async Task<bool> UpdateMusicAsync(int id, MusicUpdateDTO updatedMusic)
        {
            var music = await _musicRepository.GetByIdAsync(id);
            if (music == null) return false;

            // From Item
            if (updatedMusic.Title != null) music.Title = updatedMusic.Title;
            if (updatedMusic.Description != null) music.Description = updatedMusic.Description;
            if (updatedMusic.CoverImageUrl != null) music.CoverImageUrl = updatedMusic.CoverImageUrl;
            if (updatedMusic.Language != null) music.Language = updatedMusic.Language;
            if (updatedMusic.ShelfLocation != null) music.ShelfLocation = updatedMusic.ShelfLocation;
            if (updatedMusic.Genre != null) music.Genre = updatedMusic.Genre;
            if (updatedMusic.TotalCopies != null)
            {
                int newTotal = updatedMusic.TotalCopies.Value;
                int borrowedCopies = music.TotalCopies - music.AvailableCopies;

                if (newTotal < borrowedCopies)
                    throw new ArgumentException($"Cannot reduce total copies below the number of currently borrowed copies ({borrowedCopies})");

                int difference = newTotal - music.TotalCopies;
                music.TotalCopies = newTotal;
                music.AvailableCopies = Math.Clamp(music.AvailableCopies + difference, 0, newTotal);
            }

            // From Music
            if (updatedMusic.Artist != null) music.Artist = updatedMusic.Artist;
            if (updatedMusic.Album != null) music.Album = updatedMusic.Album;
            if (updatedMusic.ReleaseYear != null) music.ReleaseYear = updatedMusic.ReleaseYear;
            if (updatedMusic.TrackCount != null)
            {
                if (updatedMusic.TrackCount <= 0)
                    throw new ArgumentException("Track count must be greater than 0");
                music.TrackCount = updatedMusic.TrackCount;
            }
            if (updatedMusic.DurationMinutes != null)
            {
                if (updatedMusic.DurationMinutes <= 0)
                    throw new ArgumentException("Duration must be greater than 0");
                music.DurationMinutes = updatedMusic.DurationMinutes;
            }
            if (updatedMusic.Format != null) music.Format = updatedMusic.Format;
            if (updatedMusic.Label != null) music.Label = updatedMusic.Label;

            _musicRepository.Update(music);
            return await _musicRepository.SaveChangesAsync();
        }

        public async Task<bool> DeleteMusicAsync(int id)
        {
            var music = await _musicRepository.GetByIdAsync(id);
            if (music == null) return false;

            _musicRepository.Delete(music);
            return await _musicRepository.SaveChangesAsync();
        }
    }
}