using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IMusicService
    {
        Task<PagedResult<Music>> SearchMusicsAsync(MusicQueryParams query);
        Task<Music?> GetMusicByIdAsync(int id);
        Task<Music> AddMusicAsync(MusicCreateDTO musicDTO);
        Task<bool> UpdateMusicAsync(int id, MusicUpdateDTO updatedMusic);
        Task<bool> DeleteMusicAsync(int id);
    }
}
