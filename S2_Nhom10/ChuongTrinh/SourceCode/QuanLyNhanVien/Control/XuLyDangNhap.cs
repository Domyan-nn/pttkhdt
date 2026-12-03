using Microsoft.Data.SqlClient;
using S2Nhom10.QuanLyNhanVien.Data;
using S2Nhom10.QuanLyNhanVien.Entity;

namespace S2Nhom10.QuanLyNhanVien.Controller;

/// <summary>Lớp điều khiển «control» XuLyDangNhap – UC01 Đăng nhập (Hình 41).</summary>
public class XuLyDangNhap
{
    /// <summary>xácThực(thôngTin): kiểm tra tài khoản, mật khẩu, trạng thái rồi tạo phiên.</summary>
    public KetQua<PhienLamViec> XacThuc(string tenDangNhap, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            return KetQua<PhienLamViec>.Loi("Vui lòng nhập tên đăng nhập và mật khẩu.");
        try
        {
            using var gd = CSDL.Mo(giaoDich: true);
            var tk = TaiKhoan.TimTheoTenDangNhap(gd, tenDangNhap);
            // E1: thông tin sai hoặc tài khoản bị khóa
            if (tk == null || !tk.KiemTraMatKhau(matKhau))
                return KetQua<PhienLamViec>.Loi("Tên đăng nhập hoặc mật khẩu không đúng.");
            var nv = NhanVien.LayChiTiet(gd, tk.MaNhanVien);
            if (tk.TrangThai != TaiKhoan.HoatDong || nv == null || !nv.DangHoatDong)
                return KetQua<PhienLamViec>.Loi("Tài khoản đã bị khóa. Vui lòng liên hệ Admin.");
            var phien = PhienDangNhap.TaoPhien(gd, tk.MaTaiKhoan);
            gd.XacNhan();
            return KetQua<PhienLamViec>.Dung(new PhienLamViec(phien.MaPhien, tk.MaTaiKhoan, nv.MaNhanVien, nv.HoTen, tk.TenDangNhap, tk.VaiTro));
        }
        catch (SqlException ex)
        {
            return KetQua<PhienLamViec>.Loi("Không kết nối được cơ sở dữ liệu: " + ex.Message);
        }
    }

    public void DangXuat(PhienLamViec phien)
    {
        try
        {
            using var gd = CSDL.Mo();
            PhienDangNhap.VoHieu(gd, phien.MaPhien);
        }
        catch (SqlException) { /* bỏ qua khi mất kết nối */ }
    }
}
