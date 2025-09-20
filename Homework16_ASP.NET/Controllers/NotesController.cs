using Homework16_ASP.NET.Data;
using Homework16_ASP.NET.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Homework16_ASP.NET.Controllers
{
    [Authorize]
    public class NotesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NotesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var notes = await _context.Notes.Where(n => n.OwnerId == userId).ToListAsync();
            return View(notes);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Note note)
        {
            if (!ModelState.IsValid) return View(note);

            note.OwnerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            note.CreatedAt = System.DateTime.Now;

            _context.Add(note);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null || note.OwnerId != User.FindFirstValue(ClaimTypes.NameIdentifier))
                return NotFound();

            return View(note);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Note note)
        {
            if (!ModelState.IsValid) return View(note);

            var dbNote = await _context.Notes.FindAsync(note.Id);
            if (dbNote == null || dbNote.OwnerId != User.FindFirstValue(ClaimTypes.NameIdentifier))
                return NotFound();

            dbNote.Title = note.Title;
            dbNote.Content = note.Content;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null || note.OwnerId != User.FindFirstValue(ClaimTypes.NameIdentifier))
                return NotFound();

            return View(note);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null || note.OwnerId != User.FindFirstValue(ClaimTypes.NameIdentifier))
                return NotFound();

            return View(note);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note != null && note.OwnerId == User.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                _context.Notes.Remove(note);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
