using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MediaShelfApp.Data;
using MediaShelfApp.Models;

namespace MediaShelfApp.Controllers;

public class EntriesController : Controller
{
    private readonly AppDbContext _db;

    public EntriesController(AppDbContext db) => _db = db;

    public IActionResult Index(string? search, int? shelfId)
    {
        var query = _db.Entries
            .Include(e => e.Shelf)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(e => e.Title.Contains(search));
        }

        if (shelfId.HasValue)
        {
            query = query.Where(e => e.ShelfId == shelfId.Value);
        }

        var entries = query
            .OrderBy(e => e.Title)
            .ToList();

        ViewBag.Shelves = new SelectList(_db.Shelves.OrderBy(s => s.Name), "Id", "Name", shelfId);
        ViewBag.Search = search;

        return View(entries);
    }

    public IActionResult Create()
    {
        ViewBag.Shelves = new SelectList(_db.Shelves.OrderBy(s => s.Name), "Id", "Name");
        return View();
    }

    [HttpPost]
    public IActionResult Create(MediaEntry entry)
    {
        _db.Entries.Add(entry);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var entry = _db.Entries.Find(id);
        if (entry is null) return NotFound();

        ViewBag.Shelves = new SelectList(_db.Shelves.OrderBy(s => s.Name), "Id", "Name", entry.ShelfId);
        return View(entry);
    }

    [HttpPost]
    public IActionResult Edit(int id, MediaEntry input)
    {
        var entry = _db.Entries.Find(id);
        if (entry is null) return NotFound();

        entry.Title = input.Title;
        entry.Year = input.Year;
        entry.Status = input.Status;
        entry.Rating = input.Rating;
        entry.ShelfId = input.ShelfId;

        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var entry = _db.Entries.Include(e => e.Shelf).FirstOrDefault(e => e.Id == id);
        if (entry is null) return NotFound();

        return View(entry);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var entry = _db.Entries.Find(id);
        if (entry is null) return NotFound();

        _db.Entries.Remove(entry);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}