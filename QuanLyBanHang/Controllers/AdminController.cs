using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Models;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyBanHang.Controllers
{
    [Authorize(Policy = "EmployeeOrManager")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Thống kê doanh thu theo 7 ngày gần nhất
            var doanhThuData = await _context.HoaDons
                .Where(h => h.NgayTao != null)
                .GroupBy(h => h.NgayTao.Value.Date)
                .OrderBy(g => g.Key)
                .Take(7)
                .Select(g => new { Ngay = g.Key.ToString("dd/MM"), TongDoanhThu = g.Sum(x => x.TongTien ?? 0) })
                .ToListAsync();

            ViewBag.Labels = doanhThuData.Select(d => d.Ngay).ToList();
            ViewBag.Values = doanhThuData.Select(d => d.TongDoanhThu).ToList();

            // Thống kê 5 sản phẩm bán chạy nhất
            var topSanPhams = await _context.ChiTietHoaDons
                .Include(c => c.SanPham)
                .GroupBy(c => new { c.MaSp, c.SanPham.TenSp })
                .Select(g => new
                {
                    TenSp = g.Key.TenSp,
                    TongSoLuong = g.Sum(x => x.SoLuong ?? 0)
                })
                .OrderByDescending(x => x.TongSoLuong)
                .Take(5)
                .ToListAsync();

            ViewBag.TopSanPhams = topSanPhams;

            return View();
        }
    }
}