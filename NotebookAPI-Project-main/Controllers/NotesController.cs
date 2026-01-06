using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraryApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class NotesController : ControllerBase
    {
        private readonly LibraryContext _context;

        public NotesController(LibraryContext context)
        {
            _context = context;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Note>>> GetNotes()
        {
            var userId = GetUserId();
            return await _context.Notes
                .Where(n => n.UserId == userId)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<IActionResult> Create(NoteDto dto)
        {
            var note = new Note
            {
                Content = dto.Content,
                UserId = GetUserId()
            };

            _context.Notes.Add(note);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetNotes), new { id = note.Id }, note);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, NoteDto dto)
        {
            var userId = GetUserId();
            var note = await _context.Notes.FirstOrDefaultAsync(n => n.Id == id);

            if (note == null) return NotFound();
            if (note.UserId != userId) return Forbid();

            note.Content = dto.Content;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserId();
            var note = await _context.Notes.FirstOrDefaultAsync(n => n.Id == id);

            if (note == null) return NotFound();
            if (note.UserId != userId) return Forbid();

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}