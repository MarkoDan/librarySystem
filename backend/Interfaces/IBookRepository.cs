using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IBookRepository : IRepository<Book, int>
    {
        Task<PagedResult<Book>> SearchAsync(BookQueryParams query);

    }
}
