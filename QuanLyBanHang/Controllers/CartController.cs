using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Helpers;
using QuanLyBanHang.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace QuanLyBanHang.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        public List<CartItem> Cart => HttpContext.Session.Get<List<CartItem>>("GioHang") ?? new List<CartItem>();

        public IActionResult Index()
        {
            return View(Cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int id, int soLuong = 1)
        {
            var sp = await _context.SanPhams.FindAsync(id);
            if (sp == null) return NotFound();

            var gioHang = Cart;
            var item = gioHang.SingleOrDefault(p => p.MaSp == id);

            if (item == null)
            {
                gioHang.Add(new CartItem
                {
                    MaSp = sp.MaSp,
                    TenSp = sp.TenSp ?? "Sản phẩm",
                    GiaBan = sp.GiaBan,
                    SoLuong = soLuong
                });
            }
            else
            {
                item.SoLuong += soLuong;
            }

            HttpContext.Session.Set("GioHang", gioHang);
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            var gioHang = Cart;
            var item = gioHang.SingleOrDefault(p => p.MaSp == id);
            if (item != null)
            {
                gioHang.Remove(item);
                HttpContext.Session.Set("GioHang", gioHang);
            }
            return RedirectToAction("Index");
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var gioHang = Cart;
            if (!gioHang.Any()) return RedirectToAction("Index");

            var maNvString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(maNvString, out int maNv)) return Unauthorized();

            var hd = new HoaDon
            {
                MaNv = maNv,
                NgayTao = DateTime.Now,
                TongTien = gioHang.Sum(c => c.ThanhTien),
                TrangThai = "Chờ xử lý",
                GhiChu = "Khách đặt qua Website"
            };

            _context.HoaDons.Add(hd);
            await _context.SaveChangesAsync();

            foreach (var item in gioHang)
            {
                var cthd = new ChiTietHoaDon
                {
                    MaHd = hd.MaHd,
                    MaSp = item.MaSp,
                    SoLuong = item.SoLuong,
                    DonGiaTaiThoiDiem = item.GiaBan
                };
                _context.ChiTietHoaDons.Add(cthd);
            }
            await _context.SaveChangesAsync();
            HttpContext.Session.Remove("GioHang");

            TempData["Success"] = $"Đặt hàng thành công! Mã đơn: {hd.MaHd}";
            return RedirectToAction("Index", "Home");
        }
    }
}