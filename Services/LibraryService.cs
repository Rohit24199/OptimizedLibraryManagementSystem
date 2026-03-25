using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.UnitofWork;

namespace LibraryManagementSystem.Services
{
    public class LibraryService : ILibraryService
    {
        private readonly IBookRepository _repo;
        private readonly IUnitofWork _unit;

        public LibraryService(IBookRepository repo, IUnitofWork unitofWork)
        {
            _repo = repo;
            _unit = unitofWork;
        }

        public async Task AddBookAsync(Book book)
        {
            await _unit.BeginTransactionAsync();

            try
            {
                await _repo.AddAsync(book);
                await _unit.CommitAsync();
            }
            catch 
            {
                await _unit.RollbackAsync();
            }
        }

        public async Task<List<Book>> GetBooksAsync()
        {   
            return await _repo.GetAllAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task IssueBookAsync(int id)
        {
            await _unit.BeginTransactionAsync();

            try
            {
                var book = await _repo.GetByIdAsync(id);

                if (book == null)
                    throw new Exception("Book not found");

                if (book.IsIssued)
                    throw new Exception("Already issued");

                book.IsIssued = true;
                await _repo.UpdateAsync(book);
                await _unit.CommitAsync();
            }
            catch
            {
                await _unit.RollbackAsync();
            }
        }

        public async Task ReturnBookAsync(int id)
        {
            try
            {
                var book = await _repo.GetByIdAsync(id);

                if (book == null)
                    throw new Exception("Book not found");

                if (!book.IsIssued)
                    throw new Exception("Book not issued");

                book.IsIssued = false;
                await _repo.UpdateAsync(book);
                await _unit.CommitAsync();
            }
            catch
            {
                await _unit.RollbackAsync();
            }
        }

        public async Task DeleteBookAsync(int id)
        {
            await _unit.BeginTransactionAsync();

            try
            {
                var existing = await _repo.GetByIdAsync(id);

                if(existing == null)
                {
                    throw new Exception("Books Not Found");
                }

                await _repo.DeleteAsync(id);
                await _unit.CommitAsync();
            }
            catch
            {
                await _unit.RollbackAsync();
            }
        }
    }
}