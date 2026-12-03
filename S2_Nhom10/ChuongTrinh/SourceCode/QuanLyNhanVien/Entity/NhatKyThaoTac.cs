using S2Nhom10.QuanLyNhanVien.Data;

namespace S2Nhom10.QuanLyNhanVien.Entity;

/// <summary>Lớp thực thể NhatKyThaoTac (Bảng 39). Chỉ thêm mới, không sửa, không xóa (BR13).</summary>
public static class NhatKyThaoTac
{
    /// <summary>Thêm một bản ghi nhật ký cho thao tác quản trị.</summary>
    public static void GhiNhatKy(GiaoDich gd, int maTaiKhoan, string hanhDong, string doiTuong, string? noiDung)
    {
        gd.ThucThi("INSERT INTO NhatKyThaoTac (MaTaiKhoan, HanhDong, DoiTuong, NoiDung, ThoiDiem) VALUES (@tk, @hd, @dt, @nd, GETDATE())",
            ("@tk", maTaiKhoan), ("@hd", hanhDong), ("@dt", doiTuong), ("@nd", noiDung));
    }
}
