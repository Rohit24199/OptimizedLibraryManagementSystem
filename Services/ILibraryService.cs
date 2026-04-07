using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public interface ILibraryService
    {
        Task<Book> AddBookAsync(BookRequest request);

        Task<List<Book>> GetBooksAsync();

        Task<Book?> GetBookByIdAsync(int id);

        Task IssueBookAsync(int id);

        Task ReturnBookAsync(int id);

        Task DeleteBookAsync(int id);

        Task<PaginationResponse<Book>> GetBooksPaginatedAsync(int pageNumber, int pageSize);

    }
}