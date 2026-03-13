using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using backend.Repositories;

namespace backend.Services
{
    public class MagazineService : IMagazineService
    {
        private readonly IMagazineRepository _magazineRepository;


        public MagazineService(IMagazineRepository magazineRepository)
        {
            _magazineRepository = magazineRepository;
        }

        public async Task<PagedResult<Magazine>> SearchMagazineAsync(MagazineQueryParams query)
        {
            return await _magazineRepository.SearchAsync(query);

        }

        public async Task<Magazine?> GetMagazineByIdAsync(int id)
        {
            return await _magazineRepository.GetByIdAsync(id);
        }

        public async Task<Magazine> AddMagazineAsync(MagazineCreateDTO magazineDTO)
        {
            //validation
            if (string.IsNullOrWhiteSpace(magazineDTO.Title))
                throw new ArgumentException("Magazine must have a title");

            if (magazineDTO.TotalCopies < 0)
                throw new ArgumentException("Total copies cannot be negative");

            var magazine = new Magazine
            {
                //From Item
                Title = magazineDTO.Title,
                Description = magazineDTO.Description,
                Genre = magazineDTO.Genre,
                CoverImageUrl = magazineDTO.CoverImageUrl,
                Language = magazineDTO.Language ?? "English",
                ShelfLocation = magazineDTO.ShelfLocation,
                TotalCopies = magazineDTO.TotalCopies,
                AvailableCopies = magazineDTO.TotalCopies, // initially all copies are available

                //From Magazine
                PageCount = magazineDTO.PageCount,
                Publisher = magazineDTO.Publisher,
                IssueNumber = magazineDTO.IssueNumber,
                Category = magazineDTO.Category,
                PublishedDate = magazineDTO.PublishedDate
            };

            await _magazineRepository.AddAsync(magazine);
            await _magazineRepository.SaveChangesAsync();
            return magazine;


        }

        public async Task<bool> UpdateMagazineAsync(int id, MagazineUpdateDTO updatedMagazine)
        {
            var magazine = await _magazineRepository.GetByIdAsync(id);
            if (magazine == null) return false;

            if (updatedMagazine.Title != null) magazine.Title = updatedMagazine.Title;
            if (updatedMagazine.Description != null) magazine.Description = updatedMagazine.Description;
            if (updatedMagazine.CoverImageUrl != null) magazine.CoverImageUrl = updatedMagazine.CoverImageUrl;
            if (updatedMagazine.Language != null) magazine.Language = updatedMagazine.Language;
            if (updatedMagazine.ShelfLocation != null) magazine.ShelfLocation = updatedMagazine.ShelfLocation;
            if (updatedMagazine.Genre != null) magazine.Genre = updatedMagazine.Genre;
            if (updatedMagazine.PageCount != null) magazine.PageCount = updatedMagazine.PageCount;
            if (updatedMagazine.Publisher != null) magazine.Publisher = updatedMagazine.Publisher;
            if (updatedMagazine.IssueNumber != null) magazine.IssueNumber = updatedMagazine.IssueNumber;
            if (updatedMagazine.Category != null) magazine.Category = updatedMagazine.Category;
            if (updatedMagazine.PublishedDate != null) magazine.PublishedDate = updatedMagazine.PublishedDate;
            if (updatedMagazine.TotalCopies != null)
            {
                int newTotal = updatedMagazine.TotalCopies.Value;
                int borrowedCopies = magazine.TotalCopies - magazine.AvailableCopies;

                if (newTotal < borrowedCopies)
                    throw new ArgumentException($"Cannot reduce total copies below the number of currently borrowed copies ({borrowedCopies})");

                int difference = newTotal - magazine.TotalCopies;
                magazine.TotalCopies = newTotal;
                magazine.AvailableCopies = Math.Clamp(magazine.AvailableCopies + difference, 0, newTotal);
            }


            _magazineRepository.Update(magazine);
            return await _magazineRepository.SaveChangesAsync();
        }


        public async Task<bool> DeleteMagazineAsync(int id)
        {
            var magazine = await _magazineRepository.GetByIdAsync(id);
            if (magazine == null) return false;

            _magazineRepository.Delete(magazine);
            return await _magazineRepository.SaveChangesAsync();
        }

    }
}
