package com.trasua.entity;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class NhatKyThaoTac {
    private int maNhatKy;
    private final TaiKhoan nguoiThucHien;
    private String hanhDong;
    private String doiTuong;
    private String noiDung;
    private LocalDateTime thoiDiem;

    public NhatKyThaoTac(TaiKhoan nguoiThucHien) { this.nguoiThucHien = nguoiThucHien; }

    public void ghiNhatKy(String hanhDong, String doiTuong, String noiDung) {
        if (thoiDiem != null) throw new IllegalStateException("Bản ghi nhật ký không được sửa.");
        if (hanhDong == null || hanhDong.isBlank() || doiTuong == null || doiTuong.isBlank())
            throw new IllegalArgumentException("Hành động và đối tượng là bắt buộc.");
        this.hanhDong = hanhDong.trim();
        this.doiTuong = doiTuong.trim();
        this.noiDung = (noiDung == null || noiDung.isBlank()) ? null : noiDung.trim();
        this.thoiDiem = KhoDuLieu.bayGio.get();
        this.maNhatKy = KhoDuLieu.maNhatKyTiepTheo++;
        KhoDuLieu.NHAT_KY.add(this);
    }

    public static List<NhatKyThaoTac> timNhatKy(LocalDate tuNgay, LocalDate denNgay) {
        List<NhatKyThaoTac> kq = new ArrayList<>();
        for (NhatKyThaoTac n : KhoDuLieu.NHAT_KY) {
            LocalDate d = n.thoiDiem.toLocalDate();
            if (!d.isBefore(tuNgay) && !d.isAfter(denNgay)) kq.add(n);
        }
        return kq;
    }

    public int getMaNhatKy() { return maNhatKy; }
    public TaiKhoan getNguoiThucHien() { return nguoiThucHien; }
    public String getHanhDong() { return hanhDong; }
    public String getDoiTuong() { return doiTuong; }
    public String getNoiDung() { return noiDung; }
    public LocalDateTime getThoiDiem() { return thoiDiem; }
}
