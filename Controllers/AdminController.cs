
using FindIt.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FindIt.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalItems = await _context.LostFoundItems.CountAsync();

        ViewBag.LostItems = await _context.LostFoundItems
            .CountAsync(item => item.Type == "Lost");

        ViewBag.FoundItems = await _context.LostFoundItems
            .CountAsync(item => item.Type == "Found");

        return View();
    }
}
