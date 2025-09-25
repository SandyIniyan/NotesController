
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotesApp.Data;
using NotesApp.Models;

namespace NotesApp.Controllers
{
    public class NotesController : Controller
    {
        private readonly AppDbContext _db;
        public NotesController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var notes = await _db.Notes.OrderByDescending(n => n.CreatedAt).ToListAsync();
            return View(notes);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Content")] Note note)
        {
            if (!ModelState.IsValid) { return View("Index", await _db.Notes.OrderByDescending(n => n.CreatedAt).ToListAsync()); }
            note.CreatedAt = DateTime.UtcNow; _db.Add(note); await _db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Content")] Note note)
        {
            if (id != note.Id) return NotFound();
            if (!ModelState.IsValid) return View("Index", await _db.Notes.OrderByDescending(n => n.CreatedAt).ToListAsync());
            var existing = await _db.Notes.FindAsync(id); if (existing == null) return NotFound();
            existing.Title = note.Title; existing.Content = note.Content; existing.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var note = await _db.Notes.FindAsync(id);
            if (note != null) { _db.Notes.Remove(note); await _db.SaveChangesAsync(); }
            return RedirectToAction(nameof(Index));
        }
    }
}
