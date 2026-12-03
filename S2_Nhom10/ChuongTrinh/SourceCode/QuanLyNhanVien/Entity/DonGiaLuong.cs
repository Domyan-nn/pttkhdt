using S2Nhom10.QuanLyNhanVien.Data;

namespace S2Nhom10.QuanLyNhanVien.Entity;

/// <summary>
/// Lớp thực thể DonGiaLuong (Bảng 40). Lịch sử đơn giá lương theo giờ; mỗi tháng hiệu lực một mức (BR06).
/// Là bộ phận của NhanVien (quan hệ hợp thành 1 – 1..*).
/// </summary>
public class DonGiaLuong
{
    public string MaNhanVien { get; set; } = "";
    public DateTime ThangHieuLuc { get; set; }
    public decimal DonGiaGio { get; set; }

    public static DateTime DauThang(DateTime d) => new(d.Year, d.Month, 1);

    /// <summary>UC05 – lưu mức đơn giá đầu tiên khi thêm nhân viên.</summary>
    public static void GhiDonGiaBanDau(GiaoDich gd, string maNhanVien, DateTime thangHieuLuc, decimal donGiaGio)
    {
        gd.ThucThi("INSERT INTO DonGiaLuong (MaNhanVien, ThangHieuLuc, DonGiaGio) VALUES (@ma, @thang, @dg)",
            ("@ma", maNhanVien), ("@thang", DauThang(thangHieuLuc)), ("@dg", donGiaGio));
    }

    /// <summary>UC06 – thêm mức đơn giá mới theo tháng hiệu lực, giữ các mức cũ
    /// (nếu tháng đó đã có mức thì thay mức của tháng đó – UNIQUE (MaNhanVien, ThangHieuLuc)).</summary>
    public static void GhiLichSuGia(GiaoDich gd, string maNhanVien, DateTime thangHieuLuc, decimal donGiaGio)
    {
        var thang = DauThang(thangHieuLuc);
        var n = gd.ThucThi("UPDATE DonGiaLuong SET DonGiaGio = @dg WHERE MaNhanVien = @ma AND ThangHieuLuc = @thang",
            ("@ma", maNhanVien), ("@thang", thang), ("@dg", donGiaGio));
        if (n == 0) GhiDonGiaBanDau(gd, maNhanVien, thang, donGiaGio);
    }

    /// <summary>UC04 (đơn giá hiện tại), UC12 – trả mức đơn giá áp dụng cho tháng (mức có tháng hiệu lực gần nhất không sau tháng đó).</summary>
    public static decimal? LayDonGiaHieuLuc(GiaoDich gd, string maNhanVien, DateTime thang) =>
        gd.GiaTri<decimal?>(@"SELECT TOP 1 DonGiaGio FROM DonGiaLuong
            WHERE MaNhanVien = @ma AND ThangHieuLuc <= @thang ORDER BY ThangHieuLuc DESC",
            ("@ma", maNhanVien), ("@thang", DauThang(thang)));

    /// <summary>Lịch sử đơn giá (phục vụ hiển thị chi tiết hồ sơ ở UC04).</summary>
    public static List<DonGiaLuong> LayLichSu(GiaoDich gd, string maNhanVien)
    {
        var ds = new List<DonGiaLuong>();
        using var cmd = gd.Lenh("SELECT ThangHieuLuc, DonGiaGio FROM DonGiaLuong WHERE MaNhanVien = @ma ORDER BY ThangHieuLuc DESC",
            ("@ma", maNhanVien));
        using var r = cmd.ExecuteReader();
        while (r.Read()) ds.Add(new DonGiaLuong { MaNhanVien = maNhanVien, ThangHieuLuc = r.GetDateTime(0), DonGiaGio = r.GetDecimal(1) });
        return ds;
    }
}
