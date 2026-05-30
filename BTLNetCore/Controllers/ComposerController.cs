using BTLNetCore.Data;
using BTLNetCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BTLNetCore.Controllers
{
    public class ComposersController : Controller
    {
        private readonly AppDbContext _context;
        public ComposersController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var list = await _context.Composers.ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var composer = await _context.Composers
                .Include(c => c.Songs)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (composer == null) return NotFound();
            return View(composer);
        }

        // Add/Create/Edit/Delete as needed (simple CRUD)...
    }
}