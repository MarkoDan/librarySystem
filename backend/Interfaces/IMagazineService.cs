using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IMagazineService
    {
        Task<PagedResult<Magazine>> SearchMagazineAsync(MagazineQueryParams query);
        Task<Magazine?> GetMagazineByIdAsync(int id);
        Task<Magazine> AddMagazineAsync(MagazineCreateDTO magazineDTO);
        Task<bool> UpdateMagazineAsync(int id, MagazineUpdateDTO magazineDTO);
        Task<bool> DeleteMagazineAsync(int id);

    }
}
