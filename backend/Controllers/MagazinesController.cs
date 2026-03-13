using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MagazinesController : ControllerBase
    {
        private readonly IMagazineService _magazineService;

        public MagazinesController(IMagazineService magazineService)
        {
            _magazineService = magazineService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<MagazineDTO>>> GetMagazines([FromQuery] MagazineQueryParams query)
        {
            var result = await _magazineService.SearchMagazineAsync(query);
            var dtoResult = new PagedResult<MagazineDTO>(
                result.Items.Select(MapToDTO).ToList(),
                result.TotalCount, result.Page, result.PageSize);
            return Ok(dtoResult);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<MagazineDTO>> GetMagazineById(int id)
        {
            var magazine = await _magazineService.GetMagazineByIdAsync(id);
            if (magazine == null) return NotFound();
            return Ok(MapToDTO(magazine));
        }

        [HttpPost]
        public async Task<ActionResult<MagazineDTO>> AddMagazine([FromBody] MagazineCreateDTO magazine)
        {
            var addedMagazine = await _magazineService.AddMagazineAsync(magazine);
            return CreatedAtAction(nameof(GetMagazineById), new { id = addedMagazine.Id }, MapToDTO(addedMagazine));        
        
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateMagazine(int id, [FromBody] MagazineUpdateDTO magazine)
        {
            var success = await _magazineService.UpdateMagazineAsync(id, magazine);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteMagazine(int id)
        {
            var success = await _magazineService.DeleteMagazineAsync(id);
            return success ? NoContent() : NotFound();
        }


        private static MagazineDTO MapToDTO(Magazine m) => new MagazineDTO
        {
            Id = m.Id,
            Title = m.Title,
            Description = m.Description,
            CoverImageUrl = m.CoverImageUrl,
            Language = m.Language,
            ShelfLocation = m.ShelfLocation,
            Genre = m.Genre,
            PageCount = m.PageCount,
            TotalCopies = m.TotalCopies,
            AvailableCopies = m.AvailableCopies,
            ItemType = m.GetType().Name,
            Publisher = m.Publisher,
            IssueNumber = m.IssueNumber,
            Category = m.Category,
            PublishedDate = m.PublishedDate,
        };


    }
}
