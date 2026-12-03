package com.trasua.entity;

import java.util.ArrayList;
import java.util.List;
import java.util.regex.Pattern;

public class NhanVien {
    private static final Pattern MA_HOP_LE = Pattern.compile("[A-Za-z0-9_-]{2,20}");

    private String maNhanVien;
    private String hoTen;
    private String chucVu;
    private String lienHe;
    private TrangThaiNhanVien trangThai = TrangThaiNhanVien.HoatDong;

    TaiKhoan taiKhoan;
    final List<DonGiaLuong> lichSuDonGia = new ArrayList<>();

    public NhanVien(String maNhanVien, String hoTen, String chucVu, String lienHe) {
        this.maNhanVien = maNhanVien;
        this.hoTen = hoTen;
        this.chucVu = chucVu;
        this.lienHe = lienHe;
    }

    public static List<NhanVien> timHoSo(String tieuChi) {
        String k = tieuChi == null ? "" : tieuChi.trim().toLowerCase();
        List<NhanVien> kq = new ArrayList<>();
        for (NhanVien n : KhoDuLieu.NHAN_VIEN) {
            if (k.isEmpty() || n.maNhanVien.toLowerCase().contains(k)
                    || n.hoTen.toLowerCase().contains(k) || n.chucVu.toLowerCase().contains(k)) {
                kq.add(n);
            }
        }
        return kq;
    }

    public NhanVien layChiTiet() { return this; }

    public static NhanVien layHoSoCuaNguoiDung(int maTaiKhoan) {
        for (TaiKhoan t : KhoDuLieu.TAI_KHOAN)
            if (t.getMaTaiKhoan() == maTaiKhoan) return t.getNhanVien();
        return null;
    }

    public String loiThongTin() {
        if (hoTen == null || hoTen.isBlank()) return "Vui lòng nhập họ tên.";
        if (hoTen.trim().length() > 100) return "Họ tên tối đa 100 ký tự.";
        if (chucVu == null || chucVu.isBlank()) return "Vui lòng nhập chức vụ.";
        if (chucVu.trim().length() > 30) return "Chức vụ tối đa 30 ký tự.";
        if (lienHe != null && lienHe.trim().length() > 100) return "Liên hệ tối đa 100 ký tự.";
        return null;
    }

    public boolean kiemTraMaVaThongTin() {
        if (maNhanVien == null || !MA_HOP_LE.matcher(maNhanVien.trim()).matches()) return false;
        if (loiThongTin() != null) return false;
        String ma = maNhanVien.trim();
        return KhoDuLieu.NHAN_VIEN.stream().noneMatch(n -> n.maNhanVien.equalsIgnoreCase(ma));
    }

    public NhanVien taoHoSoHoatDong() {
        if (!kiemTraMaVaThongTin()) throw new IllegalStateException("Mã hoặc thông tin nhân viên không hợp lệ.");
        maNhanVien = maNhanVien.trim();
        hoTen = hoTen.trim();
        chucVu = chucVu.trim();
        lienHe = (lienHe == null || lienHe.isBlank()) ? null : lienHe.trim();
        trangThai = TrangThaiNhanVien.HoatDong;
        KhoDuLieu.NHAN_VIEN.add(this);
        return this;
    }

    public boolean kiemTraHoSoVaTrangThai() {
        return KhoDuLieu.NHAN_VIEN.contains(this) && kiemTraDangHoatDong() && loiThongTin() == null;
    }

    public void capNhatHoSo(NhanVien thongTin) {
        if (!KhoDuLieu.NHAN_VIEN.contains(this) || !kiemTraDangHoatDong())
            throw new IllegalStateException("Hồ sơ không tồn tại hoặc đã ngừng hoạt động.");
        String loi = thongTin.loiThongTin();
        if (loi != null) throw new IllegalArgumentException(loi);
        hoTen = thongTin.hoTen.trim();
        chucVu = thongTin.chucVu.trim();
        lienHe = (thongTin.lienHe == null || thongTin.lienHe.isBlank()) ? null : thongTin.lienHe.trim();
    }

    public TrangThaiNhanVien kiemTraTrangThai() { return trangThai; }

    public boolean kiemTraDangHoatDong() { return trangThai == TrangThaiNhanVien.HoatDong; }

    public boolean kiemTraNguoiNhanHoatDong() { return kiemTraDangHoatDong(); }

    public void chuyenSangNgungHoatDong() { trangThai = TrangThaiNhanVien.NgungHoatDong; }

    public String getMaNhanVien() { return maNhanVien; }
    public String getHoTen() { return hoTen; }
    public String getChucVu() { return chucVu; }
    public String getLienHe() { return lienHe; }
    public TrangThaiNhanVien getTrangThai() { return trangThai; }
    public TaiKhoan getTaiKhoan() { return taiKhoan; }
    public List<DonGiaLuong> getLichSuDonGia() { return List.copyOf(lichSuDonGia); }
}
