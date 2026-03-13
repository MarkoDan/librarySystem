using backend.DTOs;
using backend.Helpers;
using backend.Models;

namespace backend.Interfaces
{
    public interface IBookService
    {
        Task<PagedResult<Book>> SearchBooksAsync(BookQueryParams query);
        Task<Book?> GetBookByIdAsync(int id);
        Task<Book> AddBookAsync(BookCreateDTO bookDTO);
        Task<bool> UpdateBookAsync(int id, BookUpdateDTO updatedBook);
        Task<bool> DeleteBookAsync(int id);
    }
}
