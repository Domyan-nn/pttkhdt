using S2Nhom10.QuanLyNhanVien.Controller;
using S2Nhom10.QuanLyNhanVien.Entity;

namespace S2Nhom10.QuanLyNhanVien.Boundary;

/// <summary>
/// Hộp thoại nhập hồ sơ thuộc GiaoDienNhanVien:
/// UC05 nhậpHồSơVàĐơnGiá() (thêm mới) và UC06 chọnVàNhậpThôngTinMới() (cập nhật).
/// </summary>
public class GiaoDienHoSoNhanVien : Form
{
    private static readonly string[] ChucVuGoiY = { "Thu ngân", "Pha chế", "Phục vụ", "Quản lý" };

    private readonly XuLyNhanVien _xuLy;
    private readonly NhanVienChiTiet? _cu;
    private bool LaThem => _cu == null;

    private readonly TextBox _txtMa = new() { Width = GiaoDien.S(360), Font = GiaoDien.Chu, MaxLength = 20 };
    private readonly TextBox _txtTen = new() { Width = GiaoDien.S(360), Font = GiaoDien.Chu, MaxLength = 100 };
    private readonly ComboBox _cboChucVu = new() { Width = GiaoDien.S(360), Font = GiaoDien.Chu, MaxLength = 30, DropDownStyle = ComboBoxStyle.DropDown };
    private readonly TextBox _txtLienHe = new() { Width = GiaoDien.S(360), Font = GiaoDien.Chu, MaxLength = 100, PlaceholderText = "Số điện thoại hoặc email (có thể để trống)" };
    private readonly CheckBox _chkDoiDonGia = new() { Text = "Thay đổi đơn giá lương theo giờ", AutoSize = true, Font = GiaoDien.ChuDam, Margin = GiaoDien.S(0, 14, 0, 2) };
    private readonly NumericUpDown _numDonGia = new() { Width = GiaoDien.S(170), Font = GiaoDien.Chu, Maximum = 10_000_000, Increment = 1000, ThousandsSeparator = true };
    private readonly DateTimePicker _dtpThang = new() { Width = GiaoDien.S(170), Font = GiaoDien.Chu, Format = DateTimePickerFormat.Custom, CustomFormat = "MM/yyyy", ShowUpDown = true };
    private readonly Label _lblLoi = new() { AutoSize = false, Width = GiaoDien.S(360), Height = GiaoDien.S(44), ForeColor = GiaoDien.MauLoi, Font = GiaoDien.ChuNho };
    private readonly Button _btnLuu = GiaoDien.NutChinh("Lưu", 110);
    private readonly Button _btnHuy = GiaoDien.NutPhu("Hủy", 96);

    public string? MaDaLuu { get; private set; }
    public string ThongBao { get; private set; } = "";

    public GiaoDienHoSoNhanVien(XuLyNhanVien xuLy, NhanVienChiTiet? hoSoCu)
    {
        _xuLy = xuLy;
        _cu = hoSoCu;
        Text = LaThem ? "Thêm nhân viên" : $"Cập nhật nhân viên {hoSoCu!.HoSo.MaNhanVien}";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;
        Font = GiaoDien.Chu;
        GiaoDien.DatCoCuaSo(this, 440, LaThem ? 580 : 612);

        _cboChucVu.Items.AddRange(ChucVuGoiY);
        _dtpThang.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        var dau = new Panel { Dock = DockStyle.Top, Height = GiaoDien.S(56), BackColor = GiaoDien.MauChinh };
        dau.Controls.Add(new Label
        {
            Text = LaThem ? "Thêm hồ sơ nhân viên mới" : "Cập nhật hồ sơ nhân viên", Font = GiaoDien.TieuDeNho, ForeColor = Color.White,
            Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = GiaoDien.S(22, 0, 0, 0)
        });

        var f = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = GiaoDien.S(40, 10, 40, 0), AutoScroll = true };
        f.Controls.Add(GiaoDien.Nhan("Mã nhân viên *", GiaoDien.ChuDam));
        f.Controls.Add(_txtMa);
        f.Controls.Add(GiaoDien.Nhan("Họ và tên *", GiaoDien.ChuDam));
        f.Controls.Add(_txtTen);
        f.Controls.Add(GiaoDien.Nhan("Chức vụ *", GiaoDien.ChuDam));
        f.Controls.Add(_cboChucVu);
        f.Controls.Add(GiaoDien.Nhan("Liên hệ", GiaoDien.ChuDam));
        f.Controls.Add(_txtLienHe);

        if (LaThem)
        {
            f.Controls.Add(GiaoDien.Nhan("Đơn giá lương ban đầu", GiaoDien.TieuDeNho, GiaoDien.MauChinhDam));
            _numDonGia.Value = 25000;
        }
        else
        {
            var h = _cu!.HoSo;
            _txtMa.Text = h.MaNhanVien;
            _txtMa.ReadOnly = true;
            _txtMa.BackColor = GiaoDien.MauNen;
            _txtTen.Text = h.HoTen;
            _cboChucVu.Text = h.ChucVu;
            _txtLienHe.Text = h.LienHe ?? "";
            _numDonGia.Value = _cu.DonGiaHienTai ?? 0;
            f.Controls.Add(_chkDoiDonGia);
            f.Controls.Add(GiaoDien.Nhan($"Đơn giá hiện tại: {GiaoDien.Tien(_cu.DonGiaHienTai)}", GiaoDien.ChuNho, GiaoDien.MauChuPhu));
            _chkDoiDonGia.CheckedChanged += (_, _) => BatTatDonGia();
        }

        var dongDonGia = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Margin = GiaoDien.S(0, 4, 0, 0) };
        dongDonGia.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, GiaoDien.S(190)));
        dongDonGia.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, GiaoDien.S(180)));
        dongDonGia.Controls.Add(GiaoDien.Nhan("Đơn giá (đồng/giờ)"), 0, 0);
        dongDonGia.Controls.Add(GiaoDien.Nhan("Áp dụng từ tháng"), 1, 0);
        dongDonGia.Controls.Add(_numDonGia, 0, 1);
        dongDonGia.Controls.Add(_dtpThang, 1, 1);
        f.Controls.Add(dongDonGia);
        f.Controls.Add(GiaoDien.Nhan(LaThem
            ? "Đơn giá gắn với tháng bắt đầu áp dụng (BR06). Tài khoản đăng nhập cấp riêng ở UC02."
            : "Bảng lương đã tạo giữ nguyên đơn giá đã chốt; không chọn tháng đã có bảng lương.",
            GiaoDien.ChuNho, GiaoDien.MauChuPhu));
        f.Controls[^1].MaximumSize = new Size(GiaoDien.S(360), 0);
        f.Controls.Add(_lblLoi);

        var chan = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = GiaoDien.S(58), FlowDirection = FlowDirection.RightToLeft, Padding = GiaoDien.S(0, 12, 34, 0), BackColor = GiaoDien.MauNen };
        chan.Controls.Add(_btnLuu);
        chan.Controls.Add(_btnHuy);

        Controls.Add(f);
        Controls.Add(chan);
        Controls.Add(dau);
        AcceptButton = _btnLuu;
        CancelButton = _btnHuy;
        _btnHuy.DialogResult = DialogResult.Cancel;
        _btnLuu.Click += (_, _) => Luu();
        BatTatDonGia();
        Shown += (_, _) => (LaThem ? _txtMa : (Control)_txtTen).Focus();
    }

    private void BatTatDonGia()
    {
        var bat = LaThem || _chkDoiDonGia.Checked;
        _numDonGia.Enabled = bat;
        _dtpThang.Enabled = bat;
    }

    /// <summary>thêmNhânViên(thôngTin) hoặc cậpNhậtNhânViên(thôngTin); lỗi thì giữ hộp thoại và nêu nguyên nhân.</summary>
    private void Luu()
    {
        _lblLoi.Text = "";
        var nv = new NhanVien { MaNhanVien = _txtMa.Text, HoTen = _txtTen.Text, ChucVu = _cboChucVu.Text, LienHe = _txtLienHe.Text };
        KetQua kq = LaThem
            ? _xuLy.ThemNhanVien(nv, _numDonGia.Value, _dtpThang.Value)
            : _xuLy.CapNhatNhanVien(nv, _chkDoiDonGia.Checked ? _numDonGia.Value : null, _dtpThang.Value);
        if (!kq.ThanhCong)
        {
            _lblLoi.Text = kq.ThongBao;
            return;
        }
        MaDaLuu = nv.MaNhanVien.Trim();
        ThongBao = kq.ThongBao;
        DialogResult = DialogResult.OK;
        Close();
    }
}
