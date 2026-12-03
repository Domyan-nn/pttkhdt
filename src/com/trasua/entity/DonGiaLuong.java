package com.trasua.entity;

import java.math.BigDecimal;
import java.time.LocalDate;

public class DonGiaLuong {
    private int maDonGia;
    private final NhanVien nhanVien;
    private LocalDate thangHieuLuc;
    private BigDecimal donGiaGio;

    public DonGiaLuong(NhanVien nhanVien) { this.nhanVien = nhanVien; }

    public void ghiDonGiaBanDau(LocalDate thangHieuLuc, BigDecimal donGiaGio) {
        if (!nhanVien.lichSuDonGia.isEmpty())
            throw new IllegalStateException("Nhân viên đã có đơn giá ban đầu.");
        luu(thangHieuLuc, donGiaGio);
    }

    public void ghiLichSuGia(LocalDate thangHieuLuc, BigDecimal donGiaGio) {
        LocalDate thang = thangHieuLuc.withDayOfMonth(1);
        for (DonGiaLuong d : nhanVien.lichSuDonGia)
            if (d.thangHieuLuc.equals(thang)) throw new IllegalStateException("Tháng này đã có đơn giá.");
        luu(thangHieuLuc, donGiaGio);
    }

    private void luu(LocalDate thang, BigDecimal gia) {
        if (this.thangHieuLuc != null) throw new IllegalStateException("Mức đơn giá đã được lưu.");
        if (thang == null || gia == null || gia.signum() < 0 || gia.scale() > 2)
            throw new IllegalArgumentException("Đơn giá giờ phải ≥ 0, tối đa 2 chữ số thập phân.");
        this.thangHieuLuc = thang.withDayOfMonth(1);
        this.donGiaGio = gia;
        this.maDonGia = KhoDuLieu.maDonGiaTiepTheo++;
        nhanVien.lichSuDonGia.add(this);
    }

    public BigDecimal layDonGiaHieuLuc(LocalDate thang) {
        LocalDate t = thang.withDayOfMonth(1);
        DonGiaLuong tot = null;
        for (DonGiaLuong d : nhanVien.lichSuDonGia)
            if (!d.thangHieuLuc.isAfter(t) && (tot == null || d.thangHieuLuc.isAfter(tot.thangHieuLuc))) tot = d;
        return tot == null ? null : tot.donGiaGio;
    }

    public int getMaDonGia() { return maDonGia; }
    public NhanVien getNhanVien() { return nhanVien; }
    public LocalDate getThangHieuLuc() { return thangHieuLuc; }
    public BigDecimal getDonGiaGio() { return donGiaGio; }
}
