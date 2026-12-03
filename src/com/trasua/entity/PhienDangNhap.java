package com.trasua.entity;

import java.time.LocalDateTime;
import java.util.UUID;

public class PhienDangNhap {
    public static final int SO_GIO_HIEU_LUC = 8;

    private final TaiKhoan taiKhoan;
    private String maPhien;
    private LocalDateTime thoiDiemTao;
    private LocalDateTime thoiDiemHetHan;
    private TrangThaiPhien trangThai = TrangThaiPhien.VoHieu;

    public PhienDangNhap(TaiKhoan taiKhoan) { this.taiKhoan = taiKhoan; }

    public PhienDangNhap taoPhien(VaiTro vaiTro) {
        if (taiKhoan.getTrangThai() != TrangThaiTaiKhoan.HoatDong || !taiKhoan.getNhanVien().kiemTraDangHoatDong())
            throw new IllegalStateException("Tài khoản bị khóa hoặc hồ sơ đã ngừng hoạt động.");
        if (vaiTro != taiKhoan.getVaiTro()) throw new IllegalArgumentException("Vai trò không khớp tài khoản.");
        maPhien = UUID.randomUUID().toString().replace("-", "");
        thoiDiemTao = KhoDuLieu.bayGio.get();
        thoiDiemHetHan = thoiDiemTao.plusHours(SO_GIO_HIEU_LUC);
        trangThai = TrangThaiPhien.HieuLuc;
        taiKhoan.cacPhien.add(this);
        return this;
    }

    public static void voHieuPhienLienQuan(int maTaiKhoan) {
        for (TaiKhoan t : KhoDuLieu.TAI_KHOAN)
            if (t.getMaTaiKhoan() == maTaiKhoan) t.cacPhien.forEach(PhienDangNhap::voHieu);
    }

    void voHieu() { trangThai = TrangThaiPhien.VoHieu; }

    public boolean conHieuLuc() {
        return trangThai == TrangThaiPhien.HieuLuc && KhoDuLieu.bayGio.get().isBefore(thoiDiemHetHan);
    }

    public TaiKhoan getTaiKhoan() { return taiKhoan; }
    public String getMaPhien() { return maPhien; }
    public LocalDateTime getThoiDiemTao() { return thoiDiemTao; }
    public LocalDateTime getThoiDiemHetHan() { return thoiDiemHetHan; }
    public TrangThaiPhien getTrangThai() { return trangThai; }
}
