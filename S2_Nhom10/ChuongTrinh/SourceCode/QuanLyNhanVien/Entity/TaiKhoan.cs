using S2Nhom10.QuanLyNhanVien.Data;

namespace S2Nhom10.QuanLyNhanVien.Entity;

/// <summary>
/// Lớp thực thể TaiKhoan (Bảng 37). Tài khoản đăng nhập gắn với đúng một hồ sơ nhân viên (kết hợp 1 – 0..1).
/// </summary>
public class TaiKhoan
{
    public const string Admin = "Admin";
    public const string HoatDong = "HoatDong";
    public const string BiKhoa = "BiKhoa";

    public int MaTaiKhoan { get; set; }
    public string MaNhanVien { get; set; } = "";
    public string TenDangNhap { get; set; } = "";
    public string MatKhauBam { get; set; } = "";
    public string Salt { get; set; } = "";
    public string VaiTro { get; set; } = "";
    public string TrangThai { get; set; } = HoatDong;

    private const string Cot = "MaTaiKhoan, MaNhanVien, TenDangNhap, MatKhauBam, Salt, VaiTro, TrangThai";

    private static TaiKhoan? DocMot(GiaoDich gd, string where, params (string, object?)[] ps)
    {
        using var cmd = gd.Lenh($"SELECT {Cot} FROM TaiKhoan WHERE {where}", ps);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new TaiKhoan
        {
            MaTaiKhoan = r.GetInt32(0), MaNhanVien = r.GetString(1), TenDangNhap = r.GetString(2),
            MatKhauBam = r.GetString(3), Salt = r.GetString(4), VaiTro = r.GetString(5), TrangThai = r.GetString(6)
        };
    }

    /// <summary>UC01 – tìm tài khoản và trạng thái theo tên đăng nhập. {static}</summary>
    public static TaiKhoan? TimTheoTenDangNhap(GiaoDich gd, string ten) => DocMot(gd, "TenDangNhap = @ten", ("@ten", ten.Trim()));

    public static TaiKhoan? LayTheoMa(GiaoDich gd, int maTaiKhoan) => DocMot(gd, "MaTaiKhoan = @tk", ("@tk", maTaiKhoan));

    public static TaiKhoan? LayTheoNhanVien(GiaoDich gd, string maNhanVien) => DocMot(gd, "MaNhanVien = @ma", ("@ma", maNhanVien));

    /// <summary>UC01 – băm mật khẩu nhập vào với salt và so sánh với matKhauBam (BR01).</summary>
    public bool KiemTraMatKhau(string matKhau) => MatKhau.KhopVoi(matKhau, MatKhauBam, Salt);

    /// <summary>UC07 – kiểm tra sau khi ngừng hồ sơ maNhanVien vẫn còn ít nhất một Admin hoạt động (BR01). {static}</summary>
    public static bool KiemTraAdminHoatDong(GiaoDich gd, string maNhanVienSeNgung) =>
        gd.GiaTri<int>(@"SELECT COUNT(*) FROM TaiKhoan tk JOIN NhanVien nv ON nv.MaNhanVien = tk.MaNhanVien
            WHERE tk.VaiTro = N'Admin' AND tk.TrangThai = N'HoatDong' AND nv.TrangThai = N'HoatDong'
              AND tk.MaNhanVien <> @ma", ("@ma", maNhanVienSeNgung)) > 0;

    /// <summary>UC07 – khóa tài khoản của nhân viên bị ngừng hoạt động (BR02). Trả về mã tài khoản nếu có.</summary>
    public static int? KhoaTaiKhoanLienQuan(GiaoDich gd, string maNhanVien)
    {
        var tk = LayTheoNhanVien(gd, maNhanVien);
        if (tk == null) return null;
        gd.ThucThi("UPDATE TaiKhoan SET TrangThai = @tt WHERE MaTaiKhoan = @tk", ("@tk", tk.MaTaiKhoan), ("@tt", BiKhoa));
        return tk.MaTaiKhoan;
    }
}
