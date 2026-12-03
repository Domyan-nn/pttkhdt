using S2Nhom10.QuanLyNhanVien.Data;

namespace S2Nhom10.QuanLyNhanVien.Entity;

/// <summary>
/// Lớp thực thể BangLuong (Bảng 43). Trong phạm vi Quản lý nhân viên chỉ dùng phương thức kiểm tra
/// mức lương đã chốt (UC06, Hình 46); các phương thức khác thuộc nhóm Quản lý lương.
/// </summary>
public static class BangLuong
{
    /// <summary>UC06 – trả các tháng đã có bảng lương còn hiệu lực (Nhap hoặc DaCongBo): đơn giá các tháng này đã chốt. {static}</summary>
    public static List<DateTime> KiemTraMucLuongDaChot(GiaoDich gd, string maNhanVien)
    {
        var ds = new List<DateTime>();
        using var cmd = gd.Lenh("SELECT ThangLuong FROM BangLuong WHERE MaNhanVien = @ma AND TrangThai <> N'DaHuy' ORDER BY ThangLuong",
            ("@ma", maNhanVien));
        using var r = cmd.ExecuteReader();
        while (r.Read()) ds.Add(r.GetDateTime(0));
        return ds;
    }
}
