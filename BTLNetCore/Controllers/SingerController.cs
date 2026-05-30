using BTLNetCore.Data;
using BTLNetCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BTLNetCore.Controllers;

public class SingersController : Controller
{
    private readonly AppDbContext _context;

    public SingersController(AppDbContext context) => _context = context;

    // Danh sách sản phẩm
    public async Task<IActionResult> Index() 
        => View(await _context.Singers.ToListAsync());

    // Giao diện Thêm mới
    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Singer product)
    {
        if (!ModelState.IsValid) return View(product);
        _context.Add(product);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Giao diện Chỉnh sửa
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _context.Singers.FindAsync(id);
        return product == null ? NotFound() : View(product);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Singer product)
    {
        if (!ModelState.IsValid) return View(product);
        _context.Update(product);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Xử lý Xóa
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Singers.FindAsync(id);
        if (product != null)
        {
            _context.Singers.Remove(product);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}