package com.trasua.entity;

import java.security.SecureRandom;
import java.security.spec.KeySpec;
import java.util.ArrayList;
import java.util.Base64;
import java.util.List;
import javax.crypto.SecretKeyFactory;
import javax.crypto.spec.PBEKeySpec;

public class TaiKhoan {
    private int maTaiKhoan;
    private final NhanVien nhanVien;
    private final String tenDangNhap;
    private String matKhauBam;
    private String salt;
    private VaiTro vaiTro;
    private TrangThaiTaiKhoan trangThai = TrangThaiTaiKhoan.HoatDong;

    final List<PhienDangNhap> cacPhien = new ArrayList<>();

    public TaiKhoan(NhanVien nhanVien, String tenDangNhap, String matKhau, VaiTro vaiTro) {
        this.nhanVien = nhanVien;
        this.tenDangNhap = tenDangNhap;
        this.vaiTro = vaiTro;
        if (matKhau != null) datMatKhau(matKhau);
    }

    private void datMatKhau(String matKhau) {
        if (matKhau.length() < 6) throw new IllegalArgumentException("Mật khẩu tối thiểu 6 ký tự.");
        byte[] s = new byte[16];
        new SecureRandom().nextBytes(s);
        salt = Base64.getEncoder().encodeToString(s);
        matKhauBam = bam(matKhau, salt);
    }

    private static String bam(String matKhau, String salt) {
        try {
            KeySpec spec = new PBEKeySpec(matKhau.toCharArray(), Base64.getDecoder().decode(salt), 65536, 256);
            return Base64.getEncoder().encodeToString(
                    SecretKeyFactory.getInstance("PBKDF2WithHmacSHA256").generateSecret(spec).getEncoded());
        } catch (Exception e) {
            throw new IllegalStateException(e);
        }
    }

    public static TaiKhoan timTheoTenDangNhap(String ten) {
        for (TaiKhoan t : KhoDuLieu.TAI_KHOAN)
            if (t.tenDangNhap.equalsIgnoreCase(ten == null ? "" : ten.trim())) return t;
        return null;
    }

    public boolean kiemTraMatKhau(String matKhau) {
        return matKhau != null && matKhauBam != null && bam(matKhau, salt).equals(matKhauBam);
    }

    public boolean kiemTraTenVaAdminHoatDong() {
        if (tenDangNhap == null || !tenDangNhap.matches("[A-Za-z0-9_.]{3,50}")) return false;
        for (TaiKhoan t : KhoDuLieu.TAI_KHOAN)
            if (t != this && t.tenDangNhap.equalsIgnoreCase(tenDangNhap)) return false;
        boolean conAdmin = KhoDuLieu.TAI_KHOAN.stream()
                .anyMatch(t -> t != this && t.laAdminHoatDong());
        boolean thisConAdmin = vaiTro == VaiTro.Admin && trangThai == TrangThaiTaiKhoan.HoatDong
                && nhanVien.kiemTraDangHoatDong();
        return conAdmin || thisConAdmin;
    }

    public TaiKhoan taoHoacCapNhatTaiKhoan(TaiKhoan thongTin) {
        boolean daCo = KhoDuLieu.TAI_KHOAN.contains(this);
        VaiTro vtCu = vaiTro;
        TrangThaiTaiKhoan ttCu = trangThai;
        if (daCo) {
            vaiTro = thongTin.vaiTro;
            trangThai = thongTin.trangThai;
        } else {
            if (!nhanVien.kiemTraDangHoatDong())
                throw new IllegalStateException("Không cấp tài khoản cho nhân viên đã ngừng hoạt động.");
            if (nhanVien.taiKhoan != null)
                throw new IllegalStateException("Nhân viên đã có tài khoản.");
            if (matKhauBam == null) throw new IllegalStateException("Thiếu mật khẩu.");
        }
        if (trangThai == TrangThaiTaiKhoan.HoatDong && !nhanVien.kiemTraDangHoatDong()) {
            vaiTro = vtCu; trangThai = ttCu;
            throw new IllegalStateException("Hồ sơ nhân viên đã ngừng hoạt động.");
        }
        if (!kiemTraTenVaAdminHoatDong()) {
            vaiTro = vtCu; trangThai = ttCu;
            throw new IllegalStateException("Tên đăng nhập không hợp lệ/đã tồn tại hoặc sẽ không còn Admin hoạt động.");
        }
        if (!daCo) {
            maTaiKhoan = KhoDuLieu.maTaiKhoanTiepTheo++;
            KhoDuLieu.TAI_KHOAN.add(this);
            nhanVien.taiKhoan = this;
        }
        if (trangThai == TrangThaiTaiKhoan.BiKhoa) cacPhien.forEach(PhienDangNhap::voHieu);
        return this;
    }

    public static boolean kiemTraAdminHoatDong() {
        return KhoDuLieu.TAI_KHOAN.stream().anyMatch(TaiKhoan::laAdminHoatDong);
    }

    /**
     * UC07 – khóa tài khoản của nhân viên bị ngừng hoạt động (BR02) và trả mã tài khoản (null nếu chưa có).
     * Việc vô hiệu phiên do PhienDangNhap.voHieuPhienLienQuan đảm nhiệm, đúng thứ tự thông điệp ở UC07.
     */
    public static Integer khoaTaiKhoanLienQuan(String maNhanVien) {
        for (TaiKhoan t : KhoDuLieu.TAI_KHOAN)
            if (t.nhanVien.getMaNhanVien().equals(maNhanVien)) {
                t.trangThai = TrangThaiTaiKhoan.BiKhoa;
                return t.maTaiKhoan;
            }
        return null;
    }

    private boolean laAdminHoatDong() {
        return vaiTro == VaiTro.Admin && trangThai == TrangThaiTaiKhoan.HoatDong && nhanVien.kiemTraDangHoatDong();
    }

    public int getMaTaiKhoan() { return maTaiKhoan; }
    public NhanVien getNhanVien() { return nhanVien; }
    public String getTenDangNhap() { return tenDangNhap; }
    public String getMatKhauBam() { return matKhauBam; }
    public String getSalt() { return salt; }
    public VaiTro getVaiTro() { return vaiTro; }
    public TrangThaiTaiKhoan getTrangThai() { return trangThai; }
    public void datVaiTro(VaiTro v) { vaiTro = v; }
    public void datTrangThai(TrangThaiTaiKhoan t) { trangThai = t; }
}
