using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService ?? throw new ArgumentNullException(nameof(bookService));
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<BookDTO>>> GetBooks([FromQuery] BookQueryParams query)
        {
            var result = await _bookService.SearchBooksAsync(query);
            var dtoResult = new PagedResult<BookDTO>(
                result.Items.Select(MapToDTO).ToList(),
                result.TotalCount, result.Page, result.PageSize);
            return Ok(dtoResult);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BookDTO>> GetBookById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null) return NotFound();
            return Ok(MapToDTO(book));
        }

        [HttpPost]
        public async Task<ActionResult<BookDTO>> AddBook([FromBody] BookCreateDTO book)
        {
            var addedBook = await _bookService.AddBookAsync(book);
            return CreatedAtAction(nameof(GetBookById), new { id = addedBook.Id }, MapToDTO(addedBook));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] BookUpdateDTO book)
        {
            var success = await _bookService.UpdateBookAsync(id, book);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var success = await _bookService.DeleteBookAsync(id);
            return success ? NoContent() : NotFound();
        }

        private static BookDTO MapToDTO(Book b) => new BookDTO
        {
            Id = b.Id,
            Title = b.Title,
            Description = b.Description,
            Author = b.Author,
            ISBN = b.ISBN,
            Publisher = b.Publisher,
            PublishedYear = b.PublishedYear,
            TotalCopies = b.TotalCopies,
            AvailableCopies = b.AvailableCopies,
            Language = b.Language,
            CoverImageUrl = b.CoverImageUrl,
            ShelfLocation = b.ShelfLocation,
            Genre = b.Genre,
            PageCount = b.PageCount,
            ItemType = b.GetType().Name
        };
    }
}