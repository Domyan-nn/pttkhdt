using S2Nhom10.QuanLyNhanVien.Controller;
using S2Nhom10.QuanLyNhanVien.Entity;

namespace S2Nhom10.QuanLyNhanVien.Boundary;

/// <summary>
/// Lớp giao diện «boundary» GiaoDienNhanVien – màn hình Quản lý nhân viên:
/// UC04 tra cứu và xem hồ sơ, UC05 thêm, UC06 cập nhật, UC07 ngừng hoạt động (Hình 44–47).
/// </summary>
public class GiaoDienNhanVien : Form
{
    private readonly PhienLamViec _phien;
    private readonly XuLyNhanVien _xuLy;

    private readonly TextBox _txtTim = new() { Width = GiaoDien.S(280), Font = GiaoDien.Chu, PlaceholderText = "Mã, họ tên, chức vụ hoặc liên hệ…" };
    private readonly ComboBox _cboTrangThai = new() { Width = GiaoDien.S(160), DropDownStyle = ComboBoxStyle.DropDownList, Font = GiaoDien.Chu };
    private readonly Button _btnTim = GiaoDien.NutPhu("Tra cứu", 96);
    private readonly Button _btnTatCa = GiaoDien.NutPhu("Xem tất cả", 110);
    private readonly Button _btnThem = GiaoDien.NutChinh("+ Thêm nhân viên", 160);
    private readonly Button _btnCapNhat = GiaoDien.NutPhu("Cập nhật", 104);
    private readonly Button _btnNgung = GiaoDien.NutNguyHiem("Ngừng hoạt động", 160);
    private readonly DataGridView _bang = new() { Dock = DockStyle.Fill };
    private readonly DataGridView _bangDonGia = new() { Dock = DockStyle.Fill };
    private readonly ToolStripStatusLabel _lblTrangThai = new() { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Dictionary<string, Label> _giaTri = new();
    private readonly Label _lblChonHoSo = new()
    {
        Text = "Chọn một hồ sơ trong danh sách để xem chi tiết.", AutoSize = false, Dock = DockStyle.Fill,
        ForeColor = GiaoDien.MauChuPhu, TextAlign = ContentAlignment.MiddleCenter
    };
    private readonly Panel _khungChiTiet = new() { Dock = DockStyle.Fill, Visible = false };

    private NhanVienChiTiet? _dangChon;
    private bool _dangNap;

    public bool DaDangXuat { get; private set; }

    public GiaoDienNhanVien(PhienLamViec phien)
    {
        _phien = phien;
        _xuLy = new XuLyNhanVien(phien);

        Text = "Quản lý nhân viên – Quản lý cửa hàng trà sữa";
        StartPosition = FormStartPosition.CenterScreen;
        GiaoDien.DatCoCuaSo(this, 1240, 740);
        MinimumSize = GiaoDien.S(1160, 620);
        // Màn hình nhỏ hơn kích thước thiết kế thì mở toàn màn hình
        var vung = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, Width, Height);
        if (Width > vung.Width || Height > vung.Height)
        {
            MinimumSize = new Size(Math.Min(MinimumSize.Width, vung.Width), Math.Min(MinimumSize.Height, vung.Height));
            WindowState = FormWindowState.Maximized;
        }
        BackColor = GiaoDien.MauNen;
        Font = GiaoDien.Chu;

        Controls.Add(TaoThan());
        Controls.Add(TaoThanhCongCu());
        Controls.Add(TaoDauTrang());
        var tt = new StatusStrip { BackColor = Color.White, SizingGrip = false, Font = GiaoDien.ChuNho };
        tt.Items.Add(_lblTrangThai);
        tt.Items.Add(new ToolStripStatusLabel($"Phiên: {_phien.TenDangNhap} ({_phien.VaiTro})") { ForeColor = GiaoDien.MauChuPhu });
        Controls.Add(tt);

        _cboTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang hoạt động", "Ngừng hoạt động" });
        _cboTrangThai.SelectedIndex = 0;

        _btnTim.Click += (_, _) => TraCuu();
        _btnTatCa.Click += (_, _) => { _txtTim.Clear(); _cboTrangThai.SelectedIndex = 0; TraCuu(); };
        _cboTrangThai.SelectedIndexChanged += (_, _) => { if (!_dangNap) TraCuu(); };
        _txtTim.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; TraCuu(); } };
        _bang.SelectionChanged += (_, _) => { if (!_dangNap) ChonMotHoSo(); };
        _bang.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) CapNhat(); };
        _bang.CellFormatting += ToMauTrangThai;
        _btnThem.Click += (_, _) => Them();
        _btnCapNhat.Click += (_, _) => CapNhat();
        _btnNgung.Click += (_, _) => NgungHoatDong();

        Load += (_, _) => TraCuu();
    }

    // ------------------------------------------------------------------ dựng giao diện
    private Control TaoDauTrang()
    {
        var dau = new Panel { Dock = DockStyle.Top, Height = GiaoDien.S(66), BackColor = GiaoDien.MauChinh, Padding = GiaoDien.S(22, 0, 18, 0) };
        var trai = new FlowLayoutPanel { Dock = DockStyle.Left, FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false, Padding = GiaoDien.S(0, 8, 0, 0) };
        trai.Controls.Add(new Label { Text = "Quản lý nhân viên", Font = GiaoDien.TieuDe, ForeColor = Color.White, AutoSize = true, Margin = Padding.Empty });
        trai.Controls.Add(new Label { Text = "Tra cứu, thêm, cập nhật và ngừng hoạt động hồ sơ nhân viên", Font = GiaoDien.ChuNho, ForeColor = Color.FromArgb(205, 230, 222), AutoSize = true, Margin = Padding.Empty });

        var phai = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false, Padding = GiaoDien.S(0, 16, 0, 0) };
        phai.Controls.Add(new Label
        {
            Text = $"{_phien.HoTen}  •  {_phien.VaiTro}", ForeColor = Color.White, Font = GiaoDien.ChuDam, AutoSize = true, Margin = GiaoDien.S(0, 8, 12, 0)
        });
        var btnThoat = GiaoDien.TaoNutDangXuat();
        btnThoat.Click += (_, _) => DangXuat();
        phai.Controls.Add(btnThoat);

        dau.Controls.Add(trai);
        dau.Controls.Add(phai);
        return dau;
    }

    private Control TaoThanhCongCu()
    {
        var thanh = new Panel { Dock = DockStyle.Top, Height = GiaoDien.S(62), BackColor = Color.White, Padding = new Padding(GiaoDien.S(18), GiaoDien.S(14), GiaoDien.S(18), 1) };
        thanh.Paint += (_, e) => e.Graphics.DrawLine(new Pen(GiaoDien.MauVien), 0, thanh.Height - 1, thanh.Width, thanh.Height - 1);
        var trai = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        _txtTim.Margin = GiaoDien.S(0, 4, 0, 0);
        _cboTrangThai.Margin = GiaoDien.S(8, 3, 0, 0);
        trai.Controls.AddRange(new Control[] { _txtTim, _cboTrangThai, _btnTim, _btnTatCa });
        var phai = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        phai.Controls.AddRange(new Control[] { _btnCapNhat, _btnNgung, _btnThem });
        thanh.Controls.Add(trai);
        thanh.Controls.Add(phai);
        return thanh;
    }

    private Control TaoThan()
    {
        var than = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = GiaoDien.S(18, 16, 18, 12) };
        than.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        than.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, GiaoDien.S(420)));

        // Danh sách
        GiaoDien.KieuBang(_bang);
        _bang.Columns.AddRange(
            GiaoDien.Cot("Mã NV", nameof(NhanVien.MaNhanVien), 90),
            GiaoDien.Cot("Họ tên", nameof(NhanVien.HoTen), 200, gian: true),
            GiaoDien.Cot("Chức vụ", nameof(NhanVien.ChucVu), 110),
            GiaoDien.Cot("Liên hệ", nameof(NhanVien.LienHe), 170),
            GiaoDien.Cot("Trạng thái", nameof(NhanVien.TrangThaiHienThi), 140));
        than.Controls.Add(TheBao("Danh sách hồ sơ nhân viên", _bang, GiaoDien.S(0, 0, 14, 0)), 0, 0);

        // Chi tiết
        var luoi = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, AutoSize = true, Padding = GiaoDien.S(0, 4, 0, 8) };
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, GiaoDien.S(140)));
        luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (var (khoa, nhan) in new[]
        {
            ("ma", "Mã nhân viên"), ("ten", "Họ tên"), ("cv", "Chức vụ"), ("lh", "Liên hệ"), ("tt", "Trạng thái hồ sơ"),
            ("tk", "Tài khoản"), ("vt", "Vai trò"), ("ttk", "Trạng thái TK"), ("dg", "Đơn giá hiện tại")
        })
        {
            luoi.Controls.Add(new Label { Text = nhan, ForeColor = GiaoDien.MauChuPhu, AutoSize = true, Margin = GiaoDien.S(0, 5, 0, 5) });
            var v = new Label { AutoSize = true, Font = GiaoDien.ChuDam, Margin = GiaoDien.S(0, 5, 0, 5), MaximumSize = new Size(GiaoDien.S(240), 0) };
            _giaTri[khoa] = v;
            luoi.Controls.Add(v);
        }
        GiaoDien.KieuBang(_bangDonGia);
        _bangDonGia.Columns.AddRange(
            GiaoDien.Cot("Tháng hiệu lực", "Thang", 130),
            GiaoDien.Cot("Đơn giá theo giờ", "DonGia", 150, gian: true));
        var tieuDeLs = new Label { Text = "Lịch sử đơn giá lương (BR06)", Font = GiaoDien.ChuDam, ForeColor = GiaoDien.MauChinhDam, Dock = DockStyle.Top, Height = GiaoDien.S(30), TextAlign = ContentAlignment.BottomLeft };
        var khungLs = new Panel { Dock = DockStyle.Fill, Padding = GiaoDien.S(0, 4, 0, 0) };
        khungLs.Controls.Add(_bangDonGia);
        _khungChiTiet.Controls.Add(khungLs);
        _khungChiTiet.Controls.Add(tieuDeLs);
        _khungChiTiet.Controls.Add(luoi);
        var hop = new Panel { Dock = DockStyle.Fill };
        hop.Controls.Add(_khungChiTiet);
        hop.Controls.Add(_lblChonHoSo);
        than.Controls.Add(TheBao("Chi tiết hồ sơ", hop, Padding.Empty), 1, 0);
        return than;
    }

    private static Control TheBao(string tieuDe, Control noiDung, Padding le)
    {
        var the = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = GiaoDien.S(14, 8, 14, 14), Margin = le };
        the.Paint += (_, e) => e.Graphics.DrawRectangle(new Pen(GiaoDien.MauVien), 0, 0, the.Width - 1, the.Height - 1);
        var nhan = new Label { Text = tieuDe, Font = GiaoDien.TieuDeNho, ForeColor = GiaoDien.MauChinhDam, Dock = DockStyle.Top, Height = GiaoDien.S(36), TextAlign = ContentAlignment.MiddleLeft };
        the.Controls.Add(noiDung);
        the.Controls.Add(nhan);
        return the;
    }

    private void ToMauTrangThai(object? s, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || _bang.Rows[e.RowIndex].DataBoundItem is not NhanVien nv || nv.DangHoatDong) return;
        e.CellStyle!.ForeColor = Color.FromArgb(140, 140, 140);
        if (_bang.Columns[e.ColumnIndex].DataPropertyName == nameof(NhanVien.TrangThaiHienThi))
            e.CellStyle.ForeColor = GiaoDien.MauCanhBao;
    }

    // ------------------------------------------------------------------ UC04
    /// <summary>traCứu(tiêuChí) → tìmNhânViên(tiêuChí) → hiển thị danh sách.</summary>
    private void TraCuu(string? chonMa = null)
    {
        string? tt = _cboTrangThai.SelectedIndex switch { 1 => NhanVien.HoatDong, 2 => NhanVien.NgungHoatDong, _ => null };
        var kq = _xuLy.TimNhanVien(_txtTim.Text, tt);
        if (!XuLyLoi(kq)) return;
        _dangNap = true;
        _bang.DataSource = kq.DuLieu;
        _bang.ClearSelection();
        _dangNap = false;
        _lblTrangThai.Text = kq.DuLieu!.Count == 0 ? "Không tìm thấy hồ sơ phù hợp." : $"Tìm thấy {kq.DuLieu.Count} hồ sơ.";
        var ma = chonMa ?? _dangChon?.HoSo.MaNhanVien;
        var dong = _bang.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => ((NhanVien)r.DataBoundItem!).MaNhanVien == ma);
        if (dong != null) { dong.Selected = true; _bang.CurrentCell = dong.Cells[0]; }
        ChonMotHoSo();
    }

    /// <summary>chọnMộtHồSơ() → xemChiTiết(mãNhânViên).</summary>
    private void ChonMotHoSo()
    {
        // Dùng SelectedRows: khi SelectionChanged chạy, CurrentRow có thể vẫn là dòng cũ
        if (_bang.SelectedRows.Count == 0 || _bang.SelectedRows[0].DataBoundItem is not NhanVien nv)
        {
            _dangChon = null;
            HienChiTiet(null);
            return;
        }
        var kq = _xuLy.XemChiTiet(nv.MaNhanVien);
        if (!XuLyLoi(kq)) return;
        _dangChon = kq.DuLieu;
        HienChiTiet(_dangChon);
    }

    private void HienChiTiet(NhanVienChiTiet? ct)
    {
        _khungChiTiet.Visible = ct != null;
        _lblChonHoSo.Visible = ct == null;
        _btnCapNhat.Enabled = ct?.HoSo.DangHoatDong == true;
        _btnNgung.Enabled = ct?.HoSo.DangHoatDong == true;
        if (ct == null) return;
        var h = ct.HoSo;
        _giaTri["ma"].Text = h.MaNhanVien;
        _giaTri["ten"].Text = h.HoTen;
        _giaTri["cv"].Text = h.ChucVu;
        _giaTri["lh"].Text = h.LienHe ?? "—";
        _giaTri["tt"].Text = h.TrangThaiHienThi;
        _giaTri["tt"].ForeColor = h.DangHoatDong ? GiaoDien.MauChinh : GiaoDien.MauCanhBao;
        _giaTri["tk"].Text = ct.TenDangNhap ?? "Chưa cấp (UC02)";
        _giaTri["vt"].Text = ct.VaiTro == null ? "—" : ct.VaiTro == TaiKhoan.Admin ? "Admin" : "Nhân viên";
        _giaTri["ttk"].Text = ct.TrangThaiTaiKhoan switch { TaiKhoan.HoatDong => "Hoạt động", TaiKhoan.BiKhoa => "Bị khóa", _ => "—" };
        _giaTri["ttk"].ForeColor = ct.TrangThaiTaiKhoan == TaiKhoan.BiKhoa ? GiaoDien.MauLoi : Color.FromArgb(33, 37, 41);
        _giaTri["dg"].Text = GiaoDien.Tien(ct.DonGiaHienTai);
        _bangDonGia.DataSource = ct.LichSuDonGia
            .Select(d => new { Thang = d.ThangHieuLuc.ToString("MM/yyyy"), DonGia = GiaoDien.Tien(d.DonGiaGio) }).ToList();
        _bangDonGia.ClearSelection();
    }

    // ------------------------------------------------------------------ UC05, UC06, UC07
    private void Them()
    {
        using var hop = new GiaoDienHoSoNhanVien(_xuLy, null);
        if (hop.ShowDialog(this) == DialogResult.OK)
        {
            _txtTim.Clear();
            _cboTrangThai.SelectedIndex = 0;
            TraCuu(hop.MaDaLuu);
            _lblTrangThai.Text = hop.ThongBao;
        }
    }

    private void CapNhat()
    {
        if (_dangChon == null) return;
        if (!_dangChon.HoSo.DangHoatDong)
        {
            MessageBox.Show(this, "Hồ sơ đã ngừng hoạt động nên không thể cập nhật (BR02).", "Cập nhật nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var hop = new GiaoDienHoSoNhanVien(_xuLy, _dangChon);
        if (hop.ShowDialog(this) == DialogResult.OK)
        {
            TraCuu(hop.MaDaLuu);
            _lblTrangThai.Text = hop.ThongBao;
        }
    }

    /// <summary>yêuCầuNgừngNhânViên() → ngừngHoạtĐộng(mãNhânViên).</summary>
    private void NgungHoatDong()
    {
        if (_dangChon == null) return;
        var h = _dangChon.HoSo;
        var canhBao = $"Ngừng hoạt động hồ sơ {h.MaNhanVien} – {h.HoTen}?\n\n" +
                      (_dangChon.TenDangNhap != null ? $"• Tài khoản \"{_dangChon.TenDangNhap}\" sẽ bị khóa và mọi phiên đăng nhập bị vô hiệu.\n" : "") +
                      "• Hồ sơ và lịch sử nghiệp vụ được giữ lại, không bị xóa.\n• Hồ sơ đã ngừng không thể mở lại tài khoản.";
        if (MessageBox.Show(this, canhBao, "Xác nhận ngừng hoạt động", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        var kq = _xuLy.NgungHoatDong(h.MaNhanVien);
        if (!XuLyLoi(kq)) return;
        TraCuu(h.MaNhanVien);
        _lblTrangThai.Text = kq.ThongBao;
        MessageBox.Show(this, kq.ThongBao, "Ngừng hoạt động nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ------------------------------------------------------------------ tiện ích
    /// <summary>Hiển thị nguyên nhân lỗi (NFR03); phiên hết hiệu lực thì quay về màn hình đăng nhập.</summary>
    private bool XuLyLoi(KetQua kq)
    {
        if (kq.ThanhCong) return true;
        MessageBox.Show(this, kq.ThongBao, "Không thực hiện được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        if (kq.ThongBao.StartsWith("Phiên đăng nhập") || kq.ThongBao.StartsWith("Tài khoản đã bị khóa") || kq.ThongBao.StartsWith("Chỉ Admin"))
        {
            DaDangXuat = true;
            BeginInvoke(Close);
        }
        return false;
    }

    private void DangXuat()
    {
        new XuLyDangNhap().DangXuat(_phien);
        DaDangXuat = true;
        Close();
    }
}
