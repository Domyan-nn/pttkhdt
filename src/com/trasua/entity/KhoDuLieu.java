package com.trasua.entity;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.function.Supplier;

public final class KhoDuLieu {
    static final List<NhanVien> NHAN_VIEN = new ArrayList<>();
    static final List<TaiKhoan> TAI_KHOAN = new ArrayList<>();
    static final List<NhatKyThaoTac> NHAT_KY = new ArrayList<>();
    static int maTaiKhoanTiepTheo = 1;
    static int maNhatKyTiepTheo = 1;
    static int maDonGiaTiepTheo = 1;
    public static Supplier<LocalDateTime> bayGio = LocalDateTime::now;

    private KhoDuLieu() { }

    public static void xoaTatCa() {
        NHAN_VIEN.clear();
        TAI_KHOAN.clear();
        NHAT_KY.clear();
        maTaiKhoanTiepTheo = 1;
        maNhatKyTiepTheo = 1;
        maDonGiaTiepTheo = 1;
    }
}
