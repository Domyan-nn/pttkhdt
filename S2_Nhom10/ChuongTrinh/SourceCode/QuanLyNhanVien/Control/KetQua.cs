namespace S2Nhom10.QuanLyNhanVien.Controller;

/// <summary>Kết quả trả từ lớp điều khiển về lớp giao diện.</summary>
public class KetQua
{
    public bool ThanhCong { get; init; }
    public string ThongBao { get; init; } = "";

    public static KetQua Dung(string thongBao = "") => new() { ThanhCong = true, ThongBao = thongBao };
    public static KetQua Loi(string thongBao) => new() { ThanhCong = false, ThongBao = thongBao };
}

public class KetQua<T> : KetQua
{
    public T? DuLieu { get; init; }

    public static KetQua<T> Dung(T duLieu, string thongBao = "") => new() { ThanhCong = true, DuLieu = duLieu, ThongBao = thongBao };
    public static new KetQua<T> Loi(string thongBao) => new() { ThanhCong = false, ThongBao = thongBao };
}

/// <summary>Thông tin phiên đang đăng nhập (giữ ở phía giao diện).</summary>
public record PhienLamViec(string MaPhien, int MaTaiKhoan, string MaNhanVien, string HoTen, string TenDangNhap, string VaiTro)
{
    public bool LaAdmin => VaiTro == Entity.TaiKhoan.Admin;
}

/// <summary>Chi tiết hồ sơ hiển thị ở UC04.</summary>
public class NhanVienChiTiet
{
    public required Entity.NhanVien HoSo { get; init; }
    public string? TenDangNhap { get; init; }
    public string? VaiTro { get; init; }
    public string? TrangThaiTaiKhoan { get; init; }
    public decimal? DonGiaHienTai { get; init; }
    public List<Entity.DonGiaLuong> LichSuDonGia { get; init; } = new();
}
