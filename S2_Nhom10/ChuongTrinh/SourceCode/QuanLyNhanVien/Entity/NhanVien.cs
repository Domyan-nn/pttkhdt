using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using S2Nhom10.QuanLyNhanVien.Data;

namespace S2Nhom10.QuanLyNhanVien.Entity;

/// <summary>
/// Lớp thực thể NhanVien (Bảng 36 – Đặc tả lớp NhanVien). Hồ sơ nhân viên, kể cả người giữ vai trò Admin.
/// Phương thức tương ứng thông điệp gửi tới :NhanVien trong Hình 43–47 (UC03–UC07).
/// </summary>
public class NhanVien
{
    public const string HoatDong = "HoatDong";
    public const string NgungHoatDong = "NgungHoatDong";

    public string MaNhanVien { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string ChucVu { get; set; } = "";
    public string? LienHe { get; set; }
    public string TrangThai { get; set; } = HoatDong;

    public bool DangHoatDong => TrangThai == HoatDong;
    public string TrangThaiHienThi => DangHoatDong ? "Đang hoạt động" : "Ngừng hoạt động";

    private static NhanVien Doc(SqlDataReader r) => new()
    {
        MaNhanVien = r.GetString(0), HoTen = r.GetString(1), ChucVu = r.GetString(2),
        LienHe = r.IsDBNull(3) ? null : r.GetString(3), TrangThai = r.GetString(4)
    };

    private const string Cot = "MaNhanVien, HoTen, ChucVu, LienHe, TrangThai";

    /// <summary>UC04 – tìm hồ sơ theo tiêu chí (mã, họ tên, chức vụ, liên hệ) hoặc trả toàn bộ danh sách. {static}</summary>
    public static List<NhanVien> TimHoSo(GiaoDich gd, string? tieuChi, string? trangThai = null)
    {
        var ds = new List<NhanVien>();
        using var cmd = gd.Lenh($@"SELECT {Cot} FROM NhanVien
            WHERE (@tc = N'' OR MaNhanVien LIKE @like OR HoTen LIKE @like OR ChucVu LIKE @like OR LienHe LIKE @like)
              AND (@tt IS NULL OR TrangThai = @tt)
            ORDER BY MaNhanVien",
            ("@tc", (tieuChi ?? "").Trim()), ("@like", "%" + (tieuChi ?? "").Trim() + "%"), ("@tt", trangThai));
        using var r = cmd.ExecuteReader();
        while (r.Read()) ds.Add(Doc(r));
        return ds;
    }

    /// <summary>UC04 – trả thông tin chi tiết của hồ sơ được chọn.</summary>
    public static NhanVien? LayChiTiet(GiaoDich gd, string maNhanVien)
    {
        using var cmd = gd.Lenh($"SELECT {Cot} FROM NhanVien WHERE MaNhanVien = @ma", ("@ma", maNhanVien));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Doc(r) : null;
    }

    /// <summary>UC03 – lấy hồ sơ gắn với tài khoản đang đăng nhập. {static}</summary>
    public static NhanVien? LayHoSoCuaNguoiDung(GiaoDich gd, int maTaiKhoan)
    {
        var ma = gd.GiaTri<string>("SELECT MaNhanVien FROM TaiKhoan WHERE MaTaiKhoan = @tk", ("@tk", maTaiKhoan));
        return ma == null ? null : LayChiTiet(gd, ma);
    }

    /// <summary>Kiểm tra dữ liệu hồ sơ (dùng chung cho thêm và cập nhật). Trả về thông báo lỗi hoặc null.</summary>
    private string? KiemTraDuLieu()
    {
        MaNhanVien = MaNhanVien.Trim(); HoTen = HoTen.Trim(); ChucVu = ChucVu.Trim();
        LienHe = string.IsNullOrWhiteSpace(LienHe) ? null : LienHe.Trim();
        if (MaNhanVien.Length == 0) return "Vui lòng nhập mã nhân viên.";
        if (!Regex.IsMatch(MaNhanVien, @"^[A-Za-z0-9_.-]{1,20}$"))
            return "Mã nhân viên chỉ gồm chữ không dấu, số, dấu gạch và tối đa 20 ký tự.";
        if (HoTen.Length == 0) return "Vui lòng nhập họ tên.";
        if (HoTen.Length > 100) return "Họ tên tối đa 100 ký tự.";
        if (ChucVu.Length == 0) return "Vui lòng chọn hoặc nhập chức vụ.";
        if (ChucVu.Length > 30) return "Chức vụ tối đa 30 ký tự.";
        if (LienHe is { Length: > 100 }) return "Thông tin liên hệ tối đa 100 ký tự.";
        return null;
    }

    /// <summary>UC05 – kiểm tra đủ thông tin bắt buộc và mã nhân viên chưa tồn tại (BR01).</summary>
    public string? KiemTraMaVaThongTin(GiaoDich gd)
    {
        var loi = KiemTraDuLieu();
        if (loi != null) return loi;
        var trung = gd.GiaTri<int>("SELECT COUNT(*) FROM NhanVien WHERE MaNhanVien = @ma", ("@ma", MaNhanVien));
        return trung > 0 ? $"Mã nhân viên {MaNhanVien} đã tồn tại." : null;
    }

    /// <summary>UC05 – lưu hồ sơ mới với trạng thái HoatDong.</summary>
    public void TaoHoSoHoatDong(GiaoDich gd)
    {
        TrangThai = HoatDong;
        gd.ThucThi("INSERT INTO NhanVien (MaNhanVien, HoTen, ChucVu, LienHe, TrangThai) VALUES (@ma, @ten, @cv, @lh, @tt)",
            ("@ma", MaNhanVien), ("@ten", HoTen), ("@cv", ChucVu), ("@lh", LienHe), ("@tt", TrangThai));
    }

    /// <summary>UC06 – kiểm tra hồ sơ tồn tại, chưa ngừng hoạt động và dữ liệu mới hợp lệ.</summary>
    public string? KiemTraHoSoVaTrangThai(GiaoDich gd)
    {
        var hienTai = LayChiTiet(gd, MaNhanVien.Trim());
        if (hienTai == null) return $"Không tìm thấy hồ sơ {MaNhanVien}.";
        if (!hienTai.DangHoatDong) return "Hồ sơ đã ngừng hoạt động, không thể cập nhật (BR02).";
        return KiemTraDuLieu();
    }

    /// <summary>UC06 – lưu thông tin hồ sơ đã chỉnh sửa.</summary>
    public void CapNhatHoSo(GiaoDich gd)
    {
        gd.ThucThi("UPDATE NhanVien SET HoTen = @ten, ChucVu = @cv, LienHe = @lh WHERE MaNhanVien = @ma",
            ("@ma", MaNhanVien), ("@ten", HoTen), ("@cv", ChucVu), ("@lh", LienHe));
    }

    /// <summary>UC02, UC07 – trả trạng thái hiện tại của hồ sơ (null nếu không tồn tại).</summary>
    public static string? KiemTraTrangThai(GiaoDich gd, string maNhanVien) =>
        gd.GiaTri<string>("SELECT TrangThai FROM NhanVien WHERE MaNhanVien = @ma", ("@ma", maNhanVien));

    /// <summary>UC08 – kiểm tra nhân viên đang hoạt động trước khi phân ca.</summary>
    public static bool KiemTraDangHoatDong(GiaoDich gd, string maNhanVien) => KiemTraTrangThai(gd, maNhanVien) == HoatDong;

    /// <summary>UC16 – kiểm tra người nhận việc đang hoạt động.</summary>
    public static bool KiemTraNguoiNhanHoatDong(GiaoDich gd, string maNhanVien) => KiemTraDangHoatDong(gd, maNhanVien);

    /// <summary>UC07 – chuyển hồ sơ sang NgungHoatDong, giữ lịch sử (không xóa – BR14).</summary>
    public static void ChuyenSangNgungHoatDong(GiaoDich gd, string maNhanVien)
    {
        gd.ThucThi("UPDATE NhanVien SET TrangThai = @tt WHERE MaNhanVien = @ma", ("@ma", maNhanVien), ("@tt", NgungHoatDong));
    }
}
