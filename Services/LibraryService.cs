using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.UnitofWork;
using LibraryManagementSystem.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace LibraryManagementSystem.Services
{
    public class LibraryService : ILibraryService
    {
        private readonly IBookRepository _repo;
        private readonly IUnitofWork _unit;
        private readonly ILogger<LibraryService> _logger;
        private readonly IBookMapper _mapper;

        public LibraryService(IBookRepository repo, IUnitofWork unitofWork, ILogger<LibraryService> logger, IBookMapper mapper)
        {
            _repo = repo;
            _unit = unitofWork;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<Book> AddBookAsync(BookRequest request)
        {
            await _unit.BeginTransactionAsync();

            try
            {
                var book = _mapper.ToEntity(request);
                await _repo.AddAsync(book);
                await _unit.CommitAsync();
                _logger.LogInformation("Book Added: {Title} by {Author}", book.Title, book.Author);
                return book;
            }
            catch(Exception ex) 
            {
                _logger.LogError(ex, "Failed to Add book: {Title}", request.Title);
                await _unit.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Book>> GetBooksAsync()
        {  
            _logger.LogInformation("Retriving all books");

            return await _repo.GetAllAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            _logger.LogInformation("Fetching book by id: {Id}", id);
            return await _repo.GetByIdAsync(id);
        }

        public async Task IssueBookAsync(int id)
        {
            await _unit.BeginTransactionAsync();
            try
            {
                var book = await _repo.GetByIdAsync(id);

                if (book == null)
                    throw new NotFoundExceptions("Book not found");

                if (book.IsIssued)
                    throw new BadRequestExceptions("Book is already issued");

                book.IsIssued = true;
                await _repo.UpdateAsync(book);
                await _unit.CommitAsync();
                _logger.LogInformation("Book issued: {Id}", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to issue book: {Id}", id);
                await _unit.RollbackAsync();
                throw;
            }
        }

        public async Task ReturnBookAsync(int id)
        {
            await _unit.BeginTransactionAsync();
            try
            {
                var book = await _repo.GetByIdAsync(id);

                if (book == null)
                    throw new NotFoundExceptions("Book not found");

                if (!book.IsIssued)
                    throw new BadRequestExceptions("Book is not issued");

                book.IsIssued = false;
                await _repo.UpdateAsync(book);
                await _unit.CommitAsync();
                _logger.LogInformation("Book returned: {Id}", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to return book: {Id}", id);
                await _unit.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteBookAsync(int id)
        {
            await _unit.BeginTransactionAsync();
            try
            {
                await _repo.DeleteAsync(id);
                await _unit.CommitAsync();
                _logger.LogInformation("Book deleted: {Id}", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete book: {Id}", id);
                await _unit.RollbackAsync();
                throw;
            }
        }

        public async Task<PaginationResponse<Book>> GetBooksPaginatedAsync(int pageNumber, int pageSize)
        {
            var (books, totalCount) = await _repo.GetPaginatedAsync(pageNumber, pageSize);

            return new PaginationResponse<Book>
            {
                Items = books,
                PageNumber = pageNumber,
                TotalCount = totalCount
            };
        }
    }
}