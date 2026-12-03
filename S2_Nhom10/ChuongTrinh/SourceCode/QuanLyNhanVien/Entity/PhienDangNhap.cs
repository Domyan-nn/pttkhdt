using System.Security.Cryptography;
using S2Nhom10.QuanLyNhanVien.Data;

namespace S2Nhom10.QuanLyNhanVien.Entity;

/// <summary>
/// Lớp thực thể PhienDangNhap (Bảng 38). Phiên làm việc, là bộ phận của TaiKhoan (hợp thành 1 – 0..*).
/// </summary>
public class PhienDangNhap
{
    public string MaPhien { get; set; } = "";
    public int MaTaiKhoan { get; set; }
    public DateTime ThoiDiemTao { get; set; }
    public DateTime ThoiDiemHetHan { get; set; }
    public string TrangThai { get; set; } = "HieuLuc";

    /// <summary>UC01 – mở phiên mới theo vai trò của tài khoản (hạn 8 giờ).</summary>
    public static PhienDangNhap TaoPhien(GiaoDich gd, int maTaiKhoan)
    {
        var p = new PhienDangNhap
        {
            MaPhien = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),
            MaTaiKhoan = maTaiKhoan,
            ThoiDiemTao = DateTime.Now,
            ThoiDiemHetHan = DateTime.Now.AddHours(8)
        };
        gd.ThucThi("INSERT INTO PhienDangNhap (MaPhien, MaTaiKhoan, ThoiDiemTao, ThoiDiemHetHan, TrangThai) VALUES (@p, @tk, @tao, @het, N'HieuLuc')",
            ("@p", p.MaPhien), ("@tk", maTaiKhoan), ("@tao", p.ThoiDiemTao), ("@het", p.ThoiDiemHetHan));
        return p;
    }

    /// <summary>UC02, UC07 – chuyển mọi phiên còn hiệu lực của tài khoản sang VoHieu. {static}</summary>
    public static int VoHieuPhienLienQuan(GiaoDich gd, int maTaiKhoan) =>
        gd.ThucThi("UPDATE PhienDangNhap SET TrangThai = N'VoHieu' WHERE MaTaiKhoan = @tk AND TrangThai = N'HieuLuc'", ("@tk", maTaiKhoan));

    /// <summary>BR02 – kiểm tra phiên chưa hết hạn và chưa bị vô hiệu ở mỗi yêu cầu.</summary>
    public static bool ConHieuLuc(GiaoDich gd, string maPhien) =>
        gd.GiaTri<int>("SELECT COUNT(*) FROM PhienDangNhap WHERE MaPhien = @p AND TrangThai = N'HieuLuc' AND ThoiDiemHetHan > GETDATE()",
            ("@p", maPhien)) > 0;

    /// <summary>Đăng xuất: vô hiệu đúng phiên đang dùng.</summary>
    public static void VoHieu(GiaoDich gd, string maPhien) =>
        gd.ThucThi("UPDATE PhienDangNhap SET TrangThai = N'VoHieu' WHERE MaPhien = @p", ("@p", maPhien));
}
