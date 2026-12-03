using System.Globalization;
using Microsoft.Data.SqlClient;
using S2Nhom10.QuanLyNhanVien.Data;
using S2Nhom10.QuanLyNhanVien.Entity;

namespace S2Nhom10.QuanLyNhanVien.Controller;

/// <summary>
/// Lớp điều khiển «control» XuLyNhanVien – nhóm Quản lý nhân viên (UC04–UC07, Hình 44–47).
/// Mọi yêu cầu đều kiểm tra lại phiên và quyền Admin ở tầng xử lý (BR02, BR13, NFR01).
/// </summary>
public class XuLyNhanVien
{
    private readonly PhienLamViec _phien;
    private static readonly CultureInfo Vi = new("vi-VN");

    public XuLyNhanVien(PhienLamViec phien) => _phien = phien;

    /// <summary>Phiên còn hiệu lực và tài khoản hiện là Admin đang hoạt động (quyền thay đổi có hiệu lực ở yêu cầu tiếp theo).</summary>
    private string? KiemTraQuyen(GiaoDich gd)
    {
        if (!PhienDangNhap.ConHieuLuc(gd, _phien.MaPhien))
            return "Phiên đăng nhập đã hết hạn hoặc bị vô hiệu. Vui lòng đăng nhập lại.";
        var tk = TaiKhoan.LayTheoMa(gd, _phien.MaTaiKhoan);
        if (tk == null || tk.TrangThai != TaiKhoan.HoatDong)
            return "Tài khoản đã bị khóa.";
        if (tk.VaiTro != TaiKhoan.Admin)
            return "Chỉ Admin được quản lý hồ sơ nhân viên.";
        return null;
    }

    private static KetQua<T> Bat<T>(Func<KetQua<T>> thucHien)
    {
        try { return thucHien(); }
        catch (SqlException ex) { return KetQua<T>.Loi("Lỗi cơ sở dữ liệu, thao tác đã được hoàn tác: " + ex.Message); }
    }

    // ------------------------------------------------------------------ UC04
    /// <summary>tìmNhânViên(tiêuChí) – UC04 bước 1–2.</summary>
    public KetQua<List<NhanVien>> TimNhanVien(string? tieuChi, string? trangThai) => Bat(() =>
    {
        using var gd = CSDL.Mo();
        var loi = KiemTraQuyen(gd);
        if (loi != null) return KetQua<List<NhanVien>>.Loi(loi);
        return KetQua<List<NhanVien>>.Dung(NhanVien.TimHoSo(gd, tieuChi, trangThai));
    });

    /// <summary>xemChiTiết(mãNhânViên) – UC04 bước 3–4.</summary>
    public KetQua<NhanVienChiTiet> XemChiTiet(string maNhanVien) => Bat(() =>
    {
        using var gd = CSDL.Mo();
        var loi = KiemTraQuyen(gd);
        if (loi != null) return KetQua<NhanVienChiTiet>.Loi(loi);
        var nv = NhanVien.LayChiTiet(gd, maNhanVien);
        if (nv == null) return KetQua<NhanVienChiTiet>.Loi($"Không tìm thấy hồ sơ {maNhanVien}.");
        var tk = TaiKhoan.LayTheoNhanVien(gd, maNhanVien);
        return KetQua<NhanVienChiTiet>.Dung(new NhanVienChiTiet
        {
            HoSo = nv,
            TenDangNhap = tk?.TenDangNhap,
            VaiTro = tk?.VaiTro,
            TrangThaiTaiKhoan = tk?.TrangThai,
            DonGiaHienTai = DonGiaLuong.LayDonGiaHieuLuc(gd, maNhanVien, DateTime.Today),
            LichSuDonGia = DonGiaLuong.LayLichSu(gd, maNhanVien)
        });
    });

    // ------------------------------------------------------------------ UC05
    /// <summary>thêmNhânViên(thôngTin) – UC05: lưu hồ sơ hoạt động và đơn giá ban đầu trong một giao dịch.</summary>
    public KetQua ThemNhanVien(NhanVien nv, decimal donGiaGio, DateTime thangBatDau) => Bat<bool>(() =>
    {
        using var gd = CSDL.Mo(giaoDich: true);
        var loi = KiemTraQuyen(gd);
        if (loi != null) return KetQua<bool>.Loi(loi);
        // E1: thiếu thông tin, mã trùng hoặc đơn giá âm
        loi = nv.KiemTraMaVaThongTin(gd);
        if (loi == null && donGiaGio < 0) loi = "Đơn giá lương theo giờ không được âm.";
        if (loi != null) return KetQua<bool>.Loi(loi);

        nv.TaoHoSoHoatDong(gd);
        DonGiaLuong.GhiDonGiaBanDau(gd, nv.MaNhanVien, thangBatDau, donGiaGio);
        NhatKyThaoTac.GhiNhatKy(gd, _phien.MaTaiKhoan, "Thêm nhân viên", "NhanVien:" + nv.MaNhanVien,
            $"{nv.HoTen} – {nv.ChucVu}; đơn giá {donGiaGio.ToString("N0", Vi)} đ/giờ từ {thangBatDau:MM/yyyy}");
        gd.XacNhan();
        return KetQua<bool>.Dung(true, $"Đã thêm nhân viên {nv.MaNhanVien} – {nv.HoTen}. Tài khoản đăng nhập được cấp riêng ở UC02.");
    });

    // ------------------------------------------------------------------ UC06
    /// <summary>cậpNhậtNhânViên(thôngTin) – UC06. donGiaMoi = null nghĩa là không đổi đơn giá.</summary>
    public KetQua CapNhatNhanVien(NhanVien nv, decimal? donGiaMoi, DateTime thangApDung) => Bat<bool>(() =>
    {
        using var gd = CSDL.Mo(giaoDich: true);
        var loi = KiemTraQuyen(gd);
        if (loi != null) return KetQua<bool>.Loi(loi);
        // E1: dữ liệu không hợp lệ, hồ sơ đã ngừng
        loi = nv.KiemTraHoSoVaTrangThai(gd);
        if (loi != null) return KetQua<bool>.Loi(loi);

        var thang = DonGiaLuong.DauThang(thangApDung);
        if (donGiaMoi.HasValue)
        {
            if (donGiaMoi.Value < 0) return KetQua<bool>.Loi("Đơn giá lương theo giờ không được âm.");
            // E1: mức đã chốt trên bảng lương bị thay đổi (BR06) – kiểmTraMứcLươngĐãChốt()
            var daChot = BangLuong.KiemTraMucLuongDaChot(gd, nv.MaNhanVien).Where(t => t >= thang).ToList();
            if (daChot.Count > 0)
                return KetQua<bool>.Loi($"Tháng {string.Join(", ", daChot.Select(t => t.ToString("MM/yyyy")))} đã có bảng lương, đơn giá đã chốt. " +
                                        $"Hãy chọn tháng áp dụng sau {daChot.Max():MM/yyyy}.");
        }

        nv.CapNhatHoSo(gd);
        var noiDung = $"{nv.HoTen} – {nv.ChucVu}";
        if (donGiaMoi.HasValue)
        {
            DonGiaLuong.GhiLichSuGia(gd, nv.MaNhanVien, thang, donGiaMoi.Value);
            noiDung += $"; đơn giá {donGiaMoi.Value.ToString("N0", Vi)} đ/giờ từ {thang:MM/yyyy}";
        }
        NhatKyThaoTac.GhiNhatKy(gd, _phien.MaTaiKhoan, "Cập nhật nhân viên", "NhanVien:" + nv.MaNhanVien, noiDung);
        gd.XacNhan();
        return KetQua<bool>.Dung(true, $"Đã cập nhật hồ sơ {nv.MaNhanVien}. Các bảng lương đã tạo giữ nguyên đơn giá đã chốt.");
    });

    // ------------------------------------------------------------------ UC07
    /// <summary>ngừngHoạtĐộng(mãNhânViên) – UC07: ngừng hồ sơ, khóa tài khoản, vô hiệu phiên trong một giao dịch (BR02).</summary>
    public KetQua NgungHoatDong(string maNhanVien) => Bat<bool>(() =>
    {
        using var gd = CSDL.Mo(giaoDich: true);
        var loi = KiemTraQuyen(gd);
        if (loi != null) return KetQua<bool>.Loi(loi);

        var trangThai = NhanVien.KiemTraTrangThai(gd, maNhanVien);
        if (trangThai == null) return KetQua<bool>.Loi($"Không tìm thấy hồ sơ {maNhanVien}.");
        // E1: nhân viên đã ngừng
        if (trangThai == NhanVien.NgungHoatDong) return KetQua<bool>.Loi("Nhân viên này đã ngừng hoạt động.");
        if (maNhanVien == _phien.MaNhanVien) return KetQua<bool>.Loi("Không thể tự ngừng hoạt động hồ sơ của chính mình.");
        // E1: thao tác làm mất Admin hoạt động cuối cùng (BR01)
        if (!TaiKhoan.KiemTraAdminHoatDong(gd, maNhanVien))
            return KetQua<bool>.Loi("Không thể ngừng: đây là Admin đang hoạt động cuối cùng của hệ thống.");

        NhanVien.ChuyenSangNgungHoatDong(gd, maNhanVien);
        var maTk = TaiKhoan.KhoaTaiKhoanLienQuan(gd, maNhanVien);
        var soPhien = maTk.HasValue ? PhienDangNhap.VoHieuPhienLienQuan(gd, maTk.Value) : 0;
        NhatKyThaoTac.GhiNhatKy(gd, _phien.MaTaiKhoan, "Ngừng hoạt động nhân viên", "NhanVien:" + maNhanVien,
            maTk.HasValue ? $"Khóa tài khoản #{maTk}; vô hiệu {soPhien} phiên" : "Không có tài khoản liên quan");
        gd.XacNhan();
        return KetQua<bool>.Dung(true, maTk.HasValue
            ? $"Đã ngừng hoạt động {maNhanVien}, khóa tài khoản và vô hiệu {soPhien} phiên đăng nhập. Lịch sử được giữ nguyên."
            : $"Đã ngừng hoạt động {maNhanVien}. Lịch sử được giữ nguyên.");
    });
}
