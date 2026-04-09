using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Models;
using System.Threading.Tasks;
using System.Linq;

namespace QuanLyBanHang.Controllers
{
    [Authorize(Policy = "EmployeeOrManager")]
    public class AdminHoaDonController : Controller
    {
        private readonly AppDbContext _context;

        public AdminHoaDonController(AppDbContext context)
        {
            _context = context;
        }

        // Bài 1: Hiển thị danh sách tất cả đơn hàng
        public async Task<IActionResult> Index()
        {
            var hoaDons = await _context.HoaDons
                .Include(h => h.NhanVien)
                .OrderByDescending(h => h.NgayTao)
                .ToListAsync();
            return View(hoaDons);
        }

        // Bài 1: Xem chi tiết đơn hàng
        public async Task<IActionResult> Details(int id)
        {
            var hoaDon = await _context.HoaDons
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(c => c.SanPham)
                .FirstOrDefaultAsync(h => h.MaHd == id);

            if (hoaDon == null) return NotFound();
            return View(hoaDon);
        }
    }
}