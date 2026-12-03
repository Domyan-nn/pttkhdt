using S2Nhom10.QuanLyNhanVien.Boundary;
using S2Nhom10.QuanLyNhanVien.Controller;

namespace S2Nhom10.QuanLyNhanVien;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        while (true)
        {
            PhienLamViec? phien;
            using (var dn = new GiaoDienDangNhap())
            {
                if (dn.ShowDialog() != DialogResult.OK || dn.Phien == null) return;
                phien = dn.Phien;
            }
            if (!phien.LaAdmin)
            {
                // Ma trận phân quyền (Bảng 2): Nhân viên không quản lý hồ sơ người khác
                MessageBox.Show($"Tài khoản \"{phien.TenDangNhap}\" có vai trò Nhân viên nên không được dùng chức năng Quản lý nhân viên.",
                    "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                new XuLyDangNhap().DangXuat(phien);
                continue;
            }
            using var man = new GiaoDienNhanVien(phien);
            Application.Run(man);
            if (!man.DaDangXuat) { new XuLyDangNhap().DangXuat(phien); return; }
        }
    }
}
