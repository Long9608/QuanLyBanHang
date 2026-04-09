using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBanHang.Models
{
    [Table("SanPham")]
    public class SanPham
    {
        [Key]
        [Column("ma_sp")]
        public int MaSp { get; set; }

        [Column("ten_sp")]
        [StringLength(255)]
        public string? TenSp { get; set; }

        [Column("gia_ban")]
        public decimal GiaBan { get; set; }

        [Column("mo_ta")]
        public string? MoTa { get; set; }

        [Column("danh_muc")]
        [StringLength(100)]
        public string? DanhMuc { get; set; }

        [Column("trang_thai")]
        public bool? TrangThai { get; set; }

        [Column("hinh_anh")]
        [StringLength(255)]
        public string? HinhAnh { get; set; }

        public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
        public ICollection<ThongKeSanPham> ThongKeSanPhams { get; set; } = new List<ThongKeSanPham>();
    }

    [Table("NhanVien")]
    public class NhanVien
    {
        [Key]
        [Column("ma_nv")]
        public int MaNv { get; set; }

        [Column("ho_ten")]
        [StringLength(255)]
        public string? HoTen { get; set; }

        [Column("so_dien_thoai")]
        [StringLength(20)]
        public string? SoDienThoai { get; set; }

        [Column("email")]
        [StringLength(255)]
        public string? Email { get; set; }

        [Column("chuc_vu")]
        [StringLength(100)]
        public string? ChucVu { get; set; }

        [Column("trang_thai")]
        public bool? TrangThai { get; set; }

        public ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
        public ICollection<TaiKhoan> TaiKhoans { get; set; } = new List<TaiKhoan>();
    }

    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        [Column("ten_dang_nhap")]
        [StringLength(100)]
        public string TenDangNhap { get; set; } = null!;

        [Column("mat_khau")]
        [StringLength(255)]
        public string? MatKhau { get; set; }

        [Column("ma_nv")]
        public int? MaNv { get; set; }

        [Column("vai_tro")]
        [StringLength(50)]
        public string? VaiTro { get; set; }

        [Column("lan_dang_nhap_cuoi")]
        public DateTime? LanDangNhapCuoi { get; set; }

        [ForeignKey("MaNv")]
        public NhanVien? NhanVien { get; set; }
    }

    [Table("KhuyenMai")]
    public class KhuyenMai
    {
        [Key]
        [Column("ma_km")]
        public int MaKm { get; set; }

        [Column("ten_chuong_trinh")]
        [StringLength(255)]
        public string? TenChuongTrinh { get; set; }

        [Column("phan_tram_giam")]
        public int? PhanTramGiam { get; set; }

        [Column("so_tien_giam")]
        public decimal? SoTienGiam { get; set; }

        [Column("ngay_bat_dau", TypeName = "date")]
        public DateTime? NgayBatDau { get; set; }

        [Column("ngay_ket_thuc", TypeName = "date")]
        public DateTime? NgayKetThuc { get; set; }

        [Column("dieu_kien_ap_dung")]
        public string? DieuKienApDung { get; set; }

        public ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }

    [Table("HoaDon")]
    public class HoaDon
    {
        [Key]
        [Column("ma_hd")]
        public int MaHd { get; set; }

        [Column("ma_nv")]
        public int? MaNv { get; set; }

        [Column("ngay_tao")]
        public DateTime? NgayTao { get; set; }

        [Column("tong_tien")]
        public decimal? TongTien { get; set; }

        [Column("trang_thai")]
        [StringLength(50)]
        public string? TrangThai { get; set; }

        [Column("ma_km")]
        public int? MaKm { get; set; }

        [Column("ghi_chu")]
        public string? GhiChu { get; set; }

        [ForeignKey("MaNv")]
        public NhanVien? NhanVien { get; set; }

        [ForeignKey("MaKm")]
        public KhuyenMai? KhuyenMai { get; set; }

        public ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }

    [Table("ChiTietHoaDon")]
    public class ChiTietHoaDon
    {
        [Key]
        [Column("ma_cthd")]
        public int MaCthd { get; set; }

        [Column("ma_hd")]
        public int? MaHd { get; set; }

        [Column("ma_sp")]
        public int? MaSp { get; set; }

        [Column("so_luong")]
        public int? SoLuong { get; set; }

        [Column("don_gia_tai_thoi_diem")]
        public decimal? DonGiaTaiThoiDiem { get; set; }

        [ForeignKey("MaHd")]
        public HoaDon? HoaDon { get; set; }

        [ForeignKey("MaSp")]
        public SanPham? SanPham { get; set; }
    }

    [Table("ThongKeNgay")]
    public class ThongKeNgay
    {
        [Key]
        [Column("ngay", TypeName = "date")]
        public DateTime Ngay { get; set; }

        [Column("tong_doanh_thu")]
        public decimal? TongDoanhThu { get; set; }

        [Column("tong_so_hoa_don")]
        public int? TongSoHoaDon { get; set; }
    }

    [Table("ThongKeSanPham")]
    public class ThongKeSanPham
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("ngay", TypeName = "date")]
        public DateTime? Ngay { get; set; }

        [Column("ma_sp")]
        public int? MaSp { get; set; }

        [Column("so_luong")]
        public int? SoLuong { get; set; }

        [ForeignKey("MaSp")]
        public SanPham? SanPham { get; set; }
    }
}