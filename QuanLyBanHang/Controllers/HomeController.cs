using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Models;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyBanHang.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? timKiem, string? danhMuc)
        {
            var query = _context.SanPhams.AsQueryable();

            if (!string.IsNullOrEmpty(timKiem))
            {
                query = query.Where(p => p.TenSp != null && p.TenSp.Contains(timKiem));
            }

            if (!string.IsNullOrEmpty(danhMuc))
            {
                query = query.Where(p => p.DanhMuc == danhMuc);
            }

            ViewBag.DanhMucs = await _context.SanPhams
                .Where(p => p.DanhMuc != null)
                .Select(p => p.DanhMuc)
                .Distinct()
                .ToListAsync();

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var sp = await _context.SanPhams.FirstOrDefaultAsync(m => m.MaSp == id);
            if (sp == null) return NotFound();
            return View(sp);
        }
    }
}