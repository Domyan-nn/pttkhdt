using S2Nhom10.QuanLyNhanVien.Controller;

namespace S2Nhom10.QuanLyNhanVien.Boundary;

/// <summary>Lớp giao diện «boundary» GiaoDienDangNhap – UC01 Đăng nhập (Hình 41).</summary>
public class GiaoDienDangNhap : Form
{
    private readonly TextBox _txtTen = new() { Width = GiaoDien.S(300), Font = GiaoDien.Chu, PlaceholderText = "Tên đăng nhập" };
    private readonly TextBox _txtMatKhau = new() { Width = GiaoDien.S(300), Font = GiaoDien.Chu, UseSystemPasswordChar = true, PlaceholderText = "Mật khẩu" };
    private readonly Label _lblLoi = new() { AutoSize = false, Width = GiaoDien.S(300), Height = GiaoDien.S(40), ForeColor = GiaoDien.MauLoi, Font = GiaoDien.ChuNho };
    private readonly Button _btnDangNhap = GiaoDien.NutChinh("Đăng nhập", 300);
    private readonly XuLyDangNhap _xuLy = new();

    public PhienLamViec? Phien { get; private set; }

    public GiaoDienDangNhap()
    {
        Text = "Đăng nhập – Quản lý cửa hàng trà sữa";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = GiaoDien.MauNen;
        Font = GiaoDien.Chu;
        GiaoDien.DatCoCuaSo(this, 420, 370);

        var dau = new Panel { Dock = DockStyle.Top, Height = GiaoDien.S(92), BackColor = GiaoDien.MauChinh };
        dau.Controls.Add(new Label
        {
            Text = "QUẢN LÝ CỬA HÀNG TRÀ SỮA", Font = GiaoDien.TieuDeNho, ForeColor = Color.White, AutoSize = false,
            Dock = DockStyle.Top, Height = GiaoDien.S(52), TextAlign = ContentAlignment.BottomCenter
        });
        dau.Controls.Add(new Label
        {
            Text = "Phân hệ Quản lý nhân viên", Font = GiaoDien.ChuNho, ForeColor = Color.FromArgb(205, 230, 222), AutoSize = false,
            Dock = DockStyle.Bottom, Height = GiaoDien.S(32), TextAlign = ContentAlignment.TopCenter
        });

        var than = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = GiaoDien.S(60, 22, 60, 0), Dock = DockStyle.Fill };
        than.Controls.Add(GiaoDien.Nhan("Tên đăng nhập", GiaoDien.ChuDam));
        than.Controls.Add(_txtTen);
        than.Controls.Add(GiaoDien.Nhan("Mật khẩu", GiaoDien.ChuDam));
        than.Controls.Add(_txtMatKhau);
        _btnDangNhap.Margin = GiaoDien.S(0, 18, 0, 6);
        than.Controls.Add(_btnDangNhap);
        than.Controls.Add(_lblLoi);

        Controls.Add(than);
        Controls.Add(dau);
        AcceptButton = _btnDangNhap;
        _btnDangNhap.Click += (_, _) => DangNhap();
    }

    /// <summary>đăngNhập(tên, mậtKhẩu) → xácThực(thôngTin).</summary>
    private void DangNhap()
    {
        _lblLoi.Text = "";
        _btnDangNhap.Enabled = false;
        UseWaitCursor = true;
        var kq = _xuLy.XacThuc(_txtTen.Text, _txtMatKhau.Text);
        UseWaitCursor = false;
        _btnDangNhap.Enabled = true;
        if (!kq.ThanhCong)
        {
            _lblLoi.Text = kq.ThongBao;   // thông báo đăng nhập thất bại
            _txtMatKhau.SelectAll();
            _txtMatKhau.Focus();
            return;
        }
        Phien = kq.DuLieu;
        DialogResult = DialogResult.OK;   // mở chức năng theo quyền
        Close();
    }
}
