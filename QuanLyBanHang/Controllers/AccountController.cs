using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Models;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace QuanLyBanHang.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string returnUrl = "/")
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string tenDangNhap, string matKhau, string returnUrl = "/")
        {
            var user = await _context.TaiKhoans
                .Include(t => t.NhanVien)
                .FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap && u.MatKhau == matKhau);

            if (user != null)
            {
                user.LanDangNhapCuoi = DateTime.Now;
                _context.Update(user);
                await _context.SaveChangesAsync();

                var roleName = string.IsNullOrEmpty(user.VaiTro) ? "Employee" : user.VaiTro;
                var hoTen = user.NhanVien?.HoTen ?? user.TenDangNhap;
                var maNv = user.MaNv?.ToString() ?? "";

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, maNv),
                    new Claim(ClaimTypes.Name, hoTen),
                    new Claim(ClaimTypes.Role, roleName)
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return LocalRedirect(returnUrl);
            }

            ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không hợp lệ.");
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            // Tìm nhân viên theo email và lấy luôn tài khoản liên kết
            var nv = await _context.NhanViens
                .Include(n => n.TaiKhoans)
                .FirstOrDefaultAsync(n => n.Email == email);

            if (nv != null && nv.TaiKhoans.Any())
            {
                var taiKhoan = nv.TaiKhoans.First();

                // Tạo mật khẩu ngẫu nhiên 8 ký tự (OTP / Random Password)
                string newPassword = Guid.NewGuid().ToString().Substring(0, 8);
                taiKhoan.MatKhau = newPassword;

                _context.Update(taiKhoan);
                await _context.SaveChangesAsync();

                // Trong thực tế sẽ dùng SMTP gửi mail ở đây. 
                // Ở bài Lab này, ta hiển thị trực tiếp ra màn hình để test.
                TempData["SuccessMessage"] = $"Đã reset mật khẩu thành công. Mật khẩu mới của bạn là: {newPassword}";
                return RedirectToAction("Login");
            }

            TempData["ErrorMessage"] = "Không tìm thấy email hoặc nhân viên này chưa có tài khoản.";
            return RedirectToAction("ForgotPassword");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 1. Kiểm tra xem Tên đăng nhập đã bị người khác lấy chưa
                var tkExists = await _context.TaiKhoans.AnyAsync(t => t.TenDangNhap == model.TenDangNhap);
                if (tkExists)
                {
                    ModelState.AddModelError("TenDangNhap", "Tên đăng nhập này đã tồn tại, vui lòng chọn tên khác!");
                    return View(model);
                }

                // 2. Khởi tạo đối tượng Tài khoản dùng chung
                var tk = new TaiKhoan
                {
                    TenDangNhap = model.TenDangNhap,
                    MatKhau = model.MatKhau,
                    VaiTro = model.VaiTro // Sẽ là "Customer", "Employee", hoặc "Manager"
                };

                // 3. NẾU là Nhân viên hoặc Quản lý -> Bắt buộc tạo hồ sơ Nhân viên để liên kết
                if (model.VaiTro == "Employee" || model.VaiTro == "Manager")
                {
                    var nv = new NhanVien
                    {
                        HoTen = string.IsNullOrEmpty(model.HoTen) ? model.TenDangNhap : model.HoTen,
                        Email = model.Email,
                        SoDienThoai = model.SoDienThoai,
                        ChucVu = model.VaiTro == "Manager" ? "Quản trị viên" : "Nhân viên",
                        TrangThai = true // Đang làm việc
                    };

                    _context.NhanViens.Add(nv);
                    await _context.SaveChangesAsync(); // Lưu để sinh ra mã nhân viên (MaNv)

                    tk.MaNv = nv.MaNv; // Liên kết khóa ngoại!
                }
                // (Nếu là Customer thì bỏ qua bước 3, tk.MaNv sẽ mặc định là NULL)

                // 4. Lưu Tài khoản vào DB
                _context.TaiKhoans.Add(tk);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }

            return View(model);
        }
    }
}