using Task_9.Data;
using Task_9.DTOs;
using Task_9.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Task_9.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var notes = await _db.UserNotes
            .Where(o => o.AppUserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(notes);
    }

    [HttpGet]
    public IActionResult AddNote()
    {
        return View(new NoteViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddNote(NoteViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var note = new UserNote
        {
            AppUserId = GetCurrentUserId(),
            Title = model.Title,
            Content = model.Content,
            CreatedAt = DateTime.UtcNow
        };
        _db.UserNotes.Add(note);
        await _db.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNote(int id)
    {
        var userId = GetCurrentUserId();
        var note = await _db.UserNotes
            .FirstOrDefaultAsync(o => o.Id == id && o.AppUserId == userId);

        if (note != null)
        {
            _db.UserNotes.Remove(note);
            await _db.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }

    private int GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.Parse(value!);
    }
}