using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace LibraryManagementSystem.Controllers
{
    [EnableRateLimiting("leaky")]
    [ApiController]
    [Route("v1/books")]
    [Authorize]
    public class BooksController : ControllerBase
    {
        private readonly ILibraryService _service;

        public BooksController(ILibraryService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> AddBook([FromBody] BookRequest request)
        {
            var book = await _service.AddBookAsync(request);
            return Ok(new { book.Id, book.Title, book.Author, book.IsIssued });
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            /*var books = await _service.GetBooksAsync();
            var result = books.Where(b => b != null)
                .Select(b => new { b.Id, b.Title, b.Author, b.IsIssued }).ToList();
            return Ok(result);*/

            var result = await _service.GetBooksPaginatedAsync(pageNumber, pageSize);

            return Ok(new
            {
                result.PageNumber,
                result.TotalPages,
                result.TotalCount,
                result.PageSize,
               Items = result.Items.Where(b => b != null).Select(b => new { b.Id, b.Title, b.Author, b.IsIssued })
            });
        }

        [HttpPut("{id}/issue")]
        public async Task<IActionResult> IssueBook(int id)
        {
            await _service.IssueBookAsync(id);
            return Ok("Book issued successfully");
        }

        [HttpPut("{id}/return")]
        public async Task<IActionResult> ReturnBook(int id)
        {
            await _service.ReturnBookAsync(id);
            return Ok("Book returned successfully");
        }

        [HttpDelete("{id}/delete")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            await _service.DeleteBookAsync(id);
            return Ok($"Books Deleted Successfully : {id}");
        }
    }
}