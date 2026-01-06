using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.Data;
using LibraryApi.Models;

namespace LibraryApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CopiesController : ControllerBase
    {
        private readonly LibraryContext _context;

        public CopiesController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Copy>>> GetCopies()
        {
            return await _context.Copies.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Copy>> GetCopy(int id)
        {
            var copy = await _context.Copies.FindAsync(id);

            if (copy == null)
            {
                return NotFound();
            }

            return copy;
        }

        [HttpPost]
        public async Task<ActionResult<Copy>> PostCopy(Copy copy)
        {
            var book = await _context.Books.FindAsync(copy.BookId);
            if (book == null)
            {
                return BadRequest("Invalid BookId. No such book exists..");
            }

            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCopy", new { id = copy.Id }, copy);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCopy(int id, Copy copy)
        {
            if (id != copy.Id)
            {
                return BadRequest();
            }

            _context.Entry(copy).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Copies.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCopy(int id)
        {
            var copy = await _context.Copies.FindAsync(id);
            if (copy == null)
            {
                return NotFound();
            }

            _context.Copies.Remove(copy);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}