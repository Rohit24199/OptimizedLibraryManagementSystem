using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Models;
using NHibernate;
using LibraryManagementSystem.NhibernateHelper;
using LibraryManagementSystem.UnitofWork;
using NHSession = NHibernate.ISession;




namespace LibraryManagementSystem.Repository
{
    public class BookRepository : IBookRepository
    {


        private readonly IUnitofWork _uow;
        

        public BookRepository(IUnitofWork unitofWork)
        {
            _uow = unitofWork;
        }

        public async Task AddAsync(Book book)
        {
            await _uow.Session.SaveAsync(book);
            
        }
        public async Task<List<Book>> GetAllAsync()
        {
            var criteria = _uow.Session.CreateCriteria<Book>();
            var result = await criteria.ListAsync<Book>();
            return result.ToList();
        }
        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _uow.Session.GetAsync<Book>(id);
        }

        public async Task UpdateAsync(Book book)
        {
            await _uow.Session.UpdateAsync(book);
        }

        

        public async Task DeleteAsync(int id)
        {
            var book = await _uow.Session.GetAsync<Book>(id);

            if (book == null)
                throw new Exception("Book not found");

            await _uow.Session.DeleteAsync(book);
            
        }
    }
}