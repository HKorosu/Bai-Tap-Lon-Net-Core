using BTLNetCore.Data;
using BTLNetCore.Interfaces;
using BTLNetCore.Models;
using BTLNetCore.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BTLNetCore.Controllers
{
    public class SongsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPhotoService _photoService;

        public SongsController(AppDbContext context, IPhotoService photoService)
        {
            _context = context;
            _photoService = photoService;
        }

        // Index: search + paging + include
        public async Task<IActionResult> Index(string searchTerm, int page = 1)
        {
            const int pageSize = 10;
            var query = _context.Songs
                .Include(s => s.Singer)
                .Include(s => s.Composer)
                .Where(s => s.Status == 1);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(s => s.Title.Contains(searchTerm));
            }

            var totalItems = await query.CountAsync();
            var songs = await query
                .OrderByDescending(s => s.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new SongListViewModel
            {
                Songs = songs,
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                SearchTerm = searchTerm
            };

            return View(vm);
        }

        // GET: Create
        public async Task<IActionResult> Create()
        {
            await PopulateSelectLists();
            return View(new SongEditViewModel { ReleaseDate = DateTime.Today });
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SongEditViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateSelectLists();
                return View(vm);
            }

            if (vm.ReleaseDate > DateTime.Today)
            {
                ModelState.AddModelError(nameof(vm.ReleaseDate), "Ngày phát hành không được lớn hơn ngày hiện tại.");
                await PopulateSelectLists();
                return View(vm);
            }

            if (vm.ThumbnailFile != null)
            {
                var result = await _photoService.AddPhotoAsync(vm.ThumbnailFile);
                if (result.Error != null)
                {
                    ModelState.AddModelError("ThumbnailFile", "Tải ảnh thất bại.");
                    await PopulateSelectLists();
                    return View(vm);
                }
                vm.ThumbnailURL = result.SecureUrl?.AbsoluteUri ?? string.Empty;
            }

            var song = new Song
            {
                Title = vm.Title,
                Lyrics = vm.Lyrics,
                ThumbnailURL = vm.ThumbnailURL,
                MP3Link = vm.MP3Link,
                ReleaseDate = vm.ReleaseDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                SingerId = vm.SingerId,
                ComposerId = vm.ComposerId,
                Status = 1
            };

            _context.Songs.Add(song);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var song = await _context.Songs.FindAsync(id);
            if (song == null) return NotFound();

            var vm = new SongEditViewModel
            {
                Id = song.Id,
                Title = song.Title,
                Lyrics = song.Lyrics,
                ThumbnailURL = song.ThumbnailURL,
                MP3Link = song.MP3Link,
                ReleaseDate = song.ReleaseDate,
                SingerId = song.SingerId,
                ComposerId = song.ComposerId
            };
            await PopulateSelectLists();
            return View(vm);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SongEditViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateSelectLists();
                return View(vm);
            }

            var song = await _context.Songs.FindAsync(vm.Id);
            if (song == null) return NotFound();

            if (vm.ReleaseDate > DateTime.Today)
            {
                ModelState.AddModelError(nameof(vm.ReleaseDate), "Ngày phát hành không được lớn hơn ngày hiện tại.");
                await PopulateSelectLists();
                return View(vm);
            }

            if (vm.ThumbnailFile != null)
            {
                var result = await _photoService.AddPhotoAsync(vm.ThumbnailFile);
                if (result.Error != null)
                {
                    ModelState.AddModelError("ThumbnailFile", "Tải ảnh thất bại.");
                    await PopulateSelectLists();
                    return View(vm);
                }
                song.ThumbnailURL = result.SecureUrl?.AbsoluteUri ?? song.ThumbnailURL;
            }

            song.Title = vm.Title;
            song.Lyrics = vm.Lyrics;
            song.MP3Link = vm.MP3Link;
            song.ReleaseDate = vm.ReleaseDate;
            song.SingerId = vm.SingerId;
            song.ComposerId = vm.ComposerId;
            song.UpdatedAt = DateTime.UtcNow;

            _context.Songs.Update(song);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Details
        public async Task<IActionResult> Details(int id)
        {
            var song = await _context.Songs
                .Include(s => s.Singer)
                .Include(s => s.Composer)
                .FirstOrDefaultAsync(s => s.Id == id && s.Status == 1);

            if (song == null) return NotFound();
            return View(song);
        }

        // Soft delete via AJAX
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromBody] DeleteRequest req)
        {
            if (req == null || req.Id <= 0) return Json(new { success = false, message = "Invalid request" });

            var song = await _context.Songs.FindAsync(req.Id);
            if (song == null) return Json(new { success = false, message = "Không tìm thấy bài hát." });

            song.Status = 0;
            song.UpdatedAt = DateTime.UtcNow;
            _context.Songs.Update(song);
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }

        private async Task PopulateSelectLists()
        {
            ViewBag.Singers = new SelectList(await _context.Singers.ToListAsync(), "Id", "Name");
            ViewBag.Composers = new SelectList(await _context.Composers.ToListAsync(), "Id", "Name");
        }

        public class DeleteRequest
        {
            public int Id { get; set; }
        }
    }
}