import com.trasua.entity.*;
import java.math.BigDecimal;
import java.time.*;

public class KiemThuNhanVien {
    static int ok, sai;
    static void kt(String ten, boolean dk) { if (dk) ok++; else { sai++; System.out.println("SAI: " + ten); } }
    static boolean nem(Runnable r) { try { r.run(); return false; } catch (RuntimeException e) { return true; } }

    static NhanVien them(String ma, String ten) {
        return new NhanVien(ma, ten, "Thu ngân", "0900000000").taoHoSoHoatDong();
    }

    static TaiKhoan cap(NhanVien nv, String tdn, VaiTro vt) {
        return new TaiKhoan(nv, tdn, "matkhau1", vt).taoHoacCapNhatTaiKhoan(null);
    }

    public static void main(String[] a) {
        KhoDuLieu.xoaTatCa();
        LocalDateTime[] gio = { LocalDateTime.of(2026, 11, 27, 8, 0) };
        KhoDuLieu.bayGio = () -> gio[0];

        NhanVien ad = them("NV001", "Trần Minh Khoa");
        NhanVien nv = them("NV002", "Nguyễn Văn B");
        kt("moi hoat dong", nv.kiemTraDangHoatDong() && nv.kiemTraTrangThai() == TrangThaiNhanVien.HoatDong);
        kt("trung ma", !new NhanVien("nv002", "X", "y", null).kiemTraMaVaThongTin());
        kt("ma sai dinh dang", !new NhanVien("N 1", "X", "y", null).kiemTraMaVaThongTin());
        kt("ho ten rong", !new NhanVien("NV9", " ", "y", null).kiemTraMaVaThongTin());
        kt("tao khong hop le nem loi", nem(() -> new NhanVien("NV9", "", "y", null).taoHoSoHoatDong()));
        new DonGiaLuong(ad).ghiDonGiaBanDau(LocalDate.of(2026, 9, 15), new BigDecimal("25000"));
        kt("don gia ban dau", ad.getLichSuDonGia().size() == 1
                && ad.getLichSuDonGia().get(0).getThangHieuLuc().equals(LocalDate.of(2026, 9, 1)));
        kt("khong ghi ban dau lan 2", nem(() -> new DonGiaLuong(ad).ghiDonGiaBanDau(LocalDate.of(2026, 10, 1), BigDecimal.ONE)));

        kt("tim het", NhanVien.timHoSo("").size() == 2);
        kt("tim theo ten", NhanVien.timHoSo("khoa").size() == 1);
        kt("tim theo chuc vu", NhanVien.timHoSo("thu ngân").size() == 2);
        kt("chi tiet", ad.layChiTiet() == ad);
        kt("ma don gia tu tang", ad.getLichSuDonGia().get(0).getMaDonGia() == 1);

        TaiKhoan tkAd = cap(ad, "khoa", VaiTro.Admin);
        TaiKhoan tkNv = cap(nv, "vanb", VaiTro.NhanVien);
        kt("ma tai khoan tu tang", tkAd.getMaTaiKhoan() == 1 && tkNv.getMaTaiKhoan() == 2);
        kt("hash khac mk", !tkAd.getMatKhauBam().equals("matkhau1") && !tkAd.getSalt().isEmpty());
        kt("tim theo ten", TaiKhoan.timTheoTenDangNhap("KHOA") == tkAd);
        kt("tim khong co", TaiKhoan.timTheoTenDangNhap("khongco") == null);
        kt("dung mk", tkAd.kiemTraMatKhau("matkhau1"));
        kt("sai mk", !tkAd.kiemTraMatKhau("sai"));
        kt("toi da 1 tk", nem(() -> new TaiKhoan(nv, "khac", "matkhau1", VaiTro.Admin).taoHoacCapNhatTaiKhoan(null)));
        NhanVien nv3 = them("NV003", "C");
        kt("trung ten dang nhap", nem(() -> new TaiKhoan(nv3, "vanb", "matkhau1", VaiTro.NhanVien).taoHoacCapNhatTaiKhoan(null)));
        kt("mk ngan", nem(() -> new TaiKhoan(nv3, "cc1", "123", VaiTro.NhanVien)));
        kt("ten dn sai", nem(() -> new TaiKhoan(nv3, "a b", "matkhau1", VaiTro.NhanVien).taoHoacCapNhatTaiKhoan(null)));
        kt("lien ket 2 chieu", nv.getTaiKhoan() == tkNv && tkNv.getNhanVien() == nv);

        PhienDangNhap p = new PhienDangNhap(tkNv).taoPhien(VaiTro.NhanVien);
        kt("phien hieu luc", p.conHieuLuc());
        gio[0] = gio[0].plusHours(9);
        kt("phien het han", !p.conHieuLuc());
        gio[0] = gio[0].minusHours(9);
        kt("sai vai tro", nem(() -> new PhienDangNhap(tkNv).taoPhien(VaiTro.Admin)));

        TaiKhoan tt = new TaiKhoan(nv, "vanb", null, VaiTro.NhanVien);
        tt.datTrangThai(TrangThaiTaiKhoan.BiKhoa);
        tkNv.taoHoacCapNhatTaiKhoan(tt);
        kt("khoa tk vo hieu phien", tkNv.getTrangThai() == TrangThaiTaiKhoan.BiKhoa && !p.conHieuLuc()
                && p.getTrangThai() == TrangThaiPhien.VoHieu);
        kt("khong mo phien khi khoa", nem(() -> new PhienDangNhap(tkNv).taoPhien(VaiTro.NhanVien)));
        tt.datTrangThai(TrangThaiTaiKhoan.HoatDong);
        tkNv.taoHoacCapNhatTaiKhoan(tt);
        kt("mo khoa", tkNv.getTrangThai() == TrangThaiTaiKhoan.HoatDong);
        TaiKhoan khoaAd = new TaiKhoan(ad, "khoa", null, VaiTro.Admin);
        khoaAd.datTrangThai(TrangThaiTaiKhoan.BiKhoa);
        kt("khong khoa Admin cuoi", nem(() -> tkAd.taoHoacCapNhatTaiKhoan(khoaAd)));
        kt("van la admin hoat dong", tkAd.getTrangThai() == TrangThaiTaiKhoan.HoatDong && TaiKhoan.kiemTraAdminHoatDong());
        TaiKhoan haAd = new TaiKhoan(ad, "khoa", null, VaiTro.NhanVien);
        kt("khong ha vai tro Admin cuoi", nem(() -> tkAd.taoHoacCapNhatTaiKhoan(haAd)));
        TaiKhoan lenAd = new TaiKhoan(nv, "vanb", null, VaiTro.Admin);
        tkNv.taoHoacCapNhatTaiKhoan(lenAd);
        kt("len Admin", tkNv.getVaiTro() == VaiTro.Admin);
        tkAd.taoHoacCapNhatTaiKhoan(haAd);
        kt("ha vai tro khi con Admin khac", tkAd.getVaiTro() == VaiTro.NhanVien);
        kt("kiem tra ten va admin", tkNv.kiemTraTenVaAdminHoatDong());
        tkAd.taoHoacCapNhatTaiKhoan(new TaiKhoan(ad, "khoa", null, VaiTro.Admin));
        tkNv.taoHoacCapNhatTaiKhoan(new TaiKhoan(nv, "vanb", null, VaiTro.NhanVien));
        kt("khoi phuc vai tro", tkAd.getVaiTro() == VaiTro.Admin && tkNv.getVaiTro() == VaiTro.NhanVien);

        kt("kiem tra ho so", nv.kiemTraHoSoVaTrangThai());
        nv.capNhatHoSo(new NhanVien("NV002", "Nguyễn Văn Bình", "Pha chế", ""));
        kt("cap nhat ho so", nv.getHoTen().equals("Nguyễn Văn Bình") && nv.getChucVu().equals("Pha chế")
                && nv.getLienHe() == null && nv.getMaNhanVien().equals("NV002"));
        kt("cap nhat sai", nem(() -> nv.capNhatHoSo(new NhanVien("NV002", "", "x", null))));
        new DonGiaLuong(ad).ghiLichSuGia(LocalDate.of(2026, 11, 20), new BigDecimal("28000"));
        kt("trung thang", nem(() -> new DonGiaLuong(ad).ghiLichSuGia(LocalDate.of(2026, 11, 2), BigDecimal.TEN)));
        kt("don gia am", nem(() -> new DonGiaLuong(ad).ghiLichSuGia(LocalDate.of(2026, 12, 1), new BigDecimal("-1"))));
        DonGiaLuong tra = ad.getLichSuDonGia().get(0);
        kt("don gia thang 10", tra.layDonGiaHieuLuc(LocalDate.of(2026, 10, 20)).compareTo(new BigDecimal("25000")) == 0);
        kt("don gia thang 12", tra.layDonGiaHieuLuc(LocalDate.of(2026, 12, 5)).compareTo(new BigDecimal("28000")) == 0);
        kt("truoc muc dau", tra.layDonGiaHieuLuc(LocalDate.of(2026, 8, 1)) == null);

        PhienDangNhap p2 = new PhienDangNhap(tkNv).taoPhien(VaiTro.NhanVien);
        NhatKyThaoTac nk = new NhatKyThaoTac(tkAd);
        nk.ghiNhatKy("NgungHoatDong", "NV002", null);
        nv.chuyenSangNgungHoatDong();
        Integer maTkKhoa = TaiKhoan.khoaTaiKhoanLienQuan("NV002");
        kt("khoa tk lien quan", tkNv.getTrangThai() == TrangThaiTaiKhoan.BiKhoa && maTkKhoa == tkNv.getMaTaiKhoan());
        kt("khoa chua vo hieu phien", p2.conHieuLuc());
        PhienDangNhap.voHieuPhienLienQuan(maTkKhoa);
        kt("ngung hoat dong", !nv.kiemTraDangHoatDong());
        kt("khoa tk khi chua co tk", TaiKhoan.khoaTaiKhoanLienQuan("NV003") == null);
        kt("phien vo hieu", !p2.conHieuLuc());
        kt("khong cap nhat ho so ngung", !nv.kiemTraHoSoVaTrangThai() && nem(() -> nv.capNhatHoSo(new NhanVien("NV002", "A", "B", null))));
        kt("giu lich su", NhanVien.timHoSo("NV002").size() == 1);
        TaiKhoan mo = new TaiKhoan(nv, "vanb", null, VaiTro.NhanVien);
        kt("khong mo khoa khi ngung", nem(() -> tkNv.taoHoacCapNhatTaiKhoan(mo)));
        NhanVien nv4 = them("NV004", "D");
        nv4.chuyenSangNgungHoatDong();
        kt("khong cap tk cho nguoi ngung", nem(() -> new TaiKhoan(nv4, "dd44", "matkhau1", VaiTro.NhanVien).taoHoacCapNhatTaiKhoan(null)));

        kt("nhat ky ghi", NhatKyThaoTac.timNhatKy(LocalDate.of(2026, 11, 27), LocalDate.of(2026, 11, 27)).size() == 1);
        kt("nhat ky ngoai khoang", NhatKyThaoTac.timNhatKy(LocalDate.of(2026, 11, 1), LocalDate.of(2026, 11, 26)).isEmpty());
        kt("nhat ky khong sua", nem(() -> nk.ghiNhatKy("x", "y", null)));
        kt("nhat ky thieu hanh dong", nem(() -> new NhatKyThaoTac(tkAd).ghiNhatKy("", "y", null)));
        kt("nguoi thuc hien", nk.getNguoiThucHien() == tkAd && nk.getMaNhatKy() == 1);

        System.out.println("Dat " + ok + "/" + (ok + sai));
        if (sai > 0) System.exit(1);
    }
}
