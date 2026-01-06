using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks([FromQuery] int? authorId)
        {
            if (authorId == null)
            {
                return await _context.Books
                    .Include(b => b.Author)
                    .Include(b => b.Copies) 
                    .ToListAsync();
            }

            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Copies)
                .Where(b => b.AuthorId == authorId)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            var book = await _context.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();
            return book;
        }

        [HttpPost]
        public async Task<ActionResult<Book>> PostBook(BookCreateDto dto)
        {
            var author = await _context.Authors.FindAsync(dto.AuthorId);
            if (author == null) return BadRequest("Invalid Author ID");

            if (string.IsNullOrWhiteSpace(dto.Title)) return BadRequest();
            if (dto.Year < 0) return BadRequest();

            var book = new Book
            {
                Title = dto.Title,
                Year = dto.Year,
                Author = author 
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(int id, BookCreateDto dto)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            if (string.IsNullOrWhiteSpace(dto.Title) || dto.Year < 0) return BadRequest();

            var authorExists = await _context.Authors.AnyAsync(a => a.Id == dto.AuthorId);
            if (!authorExists) return BadRequest();

            book.Title = dto.Title;
            book.Year = dto.Year;
            book.AuthorId = dto.AuthorId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}