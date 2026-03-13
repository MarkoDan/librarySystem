using backend.DTOs;
using backend.Helpers;
using backend.Interfaces;
using backend.Models;

namespace backend.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<PagedResult<Book>> SearchBooksAsync(BookQueryParams query)
        {
            return await _bookRepository.SearchAsync(query);
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _bookRepository.GetByIdAsync(id);
        }

        public async Task<Book> AddBookAsync(BookCreateDTO bookDTO)
        {
            //validation
            if (string.IsNullOrWhiteSpace(bookDTO.Title))
                throw new ArgumentException("Book must have a title");

            var book = new Book
            {
                //From Item
                Title = bookDTO.Title,
                Description = bookDTO.Description,
                Genre = bookDTO.Genre,
                CoverImageUrl = bookDTO.CoverImageUrl,
                Language = bookDTO.Language ?? "English",
                ShelfLocation = bookDTO.ShelfLocation,
                TotalCopies = bookDTO.TotalCopies,
                AvailableCopies = bookDTO.TotalCopies, // initially all copies are available

                //From Book
                Author = bookDTO.Author,
                ISBN = bookDTO.ISBN,
                Publisher = bookDTO.Publisher,
                PublishedYear = bookDTO.PublishedYear,
                PageCount = bookDTO.PageCount,
            };
           
            await _bookRepository.AddAsync(book);
            await _bookRepository.SaveChangesAsync();
            return book;
        }

        public async Task<bool> UpdateBookAsync(int id, BookUpdateDTO updatedBook)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return false;

            // Only update if value was provided
            if (updatedBook.Title != null) book.Title = updatedBook.Title;
            if (updatedBook.Author != null) book.Author = updatedBook.Author;
            if (updatedBook.ISBN != null) book.ISBN = updatedBook.ISBN;
            if (updatedBook.Publisher != null) book.Publisher = updatedBook.Publisher;
            if (updatedBook.PublishedYear != null) book.PublishedYear = updatedBook.PublishedYear;
            if (updatedBook.PageCount != null) book.PageCount = updatedBook.PageCount;
            if (updatedBook.Description != null) book.Description = updatedBook.Description;
            if (updatedBook.ShelfLocation != null) book.ShelfLocation = updatedBook.ShelfLocation;
            if (updatedBook.CoverImageUrl != null) book.CoverImageUrl = updatedBook.CoverImageUrl;
            if (updatedBook.Genre != null) book.Genre = updatedBook.Genre;
            if (updatedBook.Language != null) book.Language = updatedBook.Language;
            if (updatedBook.TotalCopies != null)
            {
                int newTotal = updatedBook.TotalCopies.Value;
                int borrowedCopies = book.TotalCopies - book.AvailableCopies;

                if (newTotal < borrowedCopies)
                    throw new ArgumentException($"Cannot reduce total copies below the number of currently borrowed copies ({borrowedCopies})");

                int difference = newTotal - book.TotalCopies;
                book.TotalCopies = newTotal;
                book.AvailableCopies = Math.Clamp(book.AvailableCopies + difference, 0, newTotal);
            }


            _bookRepository.Update(book);
            return await _bookRepository.SaveChangesAsync();
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null) return false;

            _bookRepository.Delete(book);
            return await _bookRepository.SaveChangesAsync();
        }
    }
}
