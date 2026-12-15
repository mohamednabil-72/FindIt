
using FindIt.Data;
using FindIt.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindIt.Controllers;

[Authorize]
public class ItemsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ItemsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // READ: Display all items
    public async Task<IActionResult> Index()
    {
        var items = await _context.LostFoundItems.ToListAsync();

        return View(items);
    }

    // CREATE: Display create form
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // CREATE: Save new item
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(LostFoundItem item)
    {
        if (ModelState.IsValid)
        {
            _context.LostFoundItems.Add(item);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(item);
    }

    // DETAILS: Display item details
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var item = await _context.LostFoundItems
            .FirstOrDefaultAsync(m => m.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }

    // EDIT: Display edit form
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var item = await _context.LostFoundItems.FindAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }

    // EDIT: Save changes
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, LostFoundItem item)
    {
        if (id != item.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            _context.LostFoundItems.Update(item);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(item);
    }
    // DELETE: Display confirmation page
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var item = await _context.LostFoundItems
            .FirstOrDefaultAsync(m => m.Id == id);

        if (item == null)
        {
            return NotFound();
        }

        return View(item);
    }

    // DELETE: Remove item from database
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _context.LostFoundItems.FindAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        _context.LostFoundItems.Remove(item);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
