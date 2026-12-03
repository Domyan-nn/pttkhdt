namespace S2Nhom10.QuanLyNhanVien.Boundary;

/// <summary>Màu sắc, phông chữ và các hàm tạo điều khiển dùng chung cho mọi màn hình (NFR03 – trình bày thống nhất).</summary>
/// <remarks>
/// Mọi kích thước viết theo màn hình 100% (96 dpi) rồi nhân với <see cref="TiLe"/>, kể cả cỡ chữ,
/// nên giao diện giữ đúng tỉ lệ khi Windows đặt tỉ lệ hiển thị 125%, 150%, 200%…
/// </remarks>
internal static class GiaoDien
{
    /// <summary>Tỉ lệ hiển thị của màn hình (1 = 100%, 2 = 200%).</summary>
    public static readonly float TiLe = LayTiLe();

    static GiaoDien() { }

    private static float LayTiLe()
    {
        using var g = Graphics.FromHwnd(IntPtr.Zero);
        return Math.Max(1f, g.DpiX / 96f);
    }

    /// <summary>Đổi kích thước thiết kế (px ở 100%) sang px thực tế.</summary>
    public static int S(int px) => (int)Math.Round(px * TiLe);
    public static Size S(int rong, int cao) => new(S(rong), S(cao));
    public static Padding S(int trai, int tren, int phai, int duoi) => new(S(trai), S(tren), S(phai), S(duoi));

    private static Font TaoChu(string ten, float co) => new(ten, co * 96f / 72f * TiLe, GraphicsUnit.Pixel);

    public static readonly Color MauChinh = Color.FromArgb(35, 99, 86);       // xanh trà
    public static readonly Color MauChinhDam = Color.FromArgb(24, 72, 62);
    public static readonly Color MauNen = Color.FromArgb(244, 246, 245);
    public static readonly Color MauVien = Color.FromArgb(214, 221, 218);
    public static readonly Color MauChuPhu = Color.FromArgb(96, 108, 104);
    public static readonly Color MauLoi = Color.FromArgb(185, 45, 45);
    public static readonly Color MauCanhBao = Color.FromArgb(168, 92, 20);

    public static readonly Font Chu = TaoChu("Segoe UI", 10F);
    public static readonly Font ChuDam = TaoChu("Segoe UI Semibold", 10F);
    public static readonly Font ChuNho = TaoChu("Segoe UI", 9F);
    public static readonly Font TieuDe = TaoChu("Segoe UI Semibold", 15F);
    public static readonly Font TieuDeNho = TaoChu("Segoe UI Semibold", 11.5F);

    public static Button NutChinh(string chu, int rong = 140) => TaoNut(chu, rong, MauChinh, Color.White, MauChinh);
    public static Button NutPhu(string chu, int rong = 120) => TaoNut(chu, rong, Color.White, MauChinhDam, MauVien);
    public static Button NutNguyHiem(string chu, int rong = 150) => TaoNut(chu, rong, Color.White, MauLoi, Color.FromArgb(225, 180, 180));

    public static Button TaoNutDangXuat()
    {
        var b = TaoNut("Đăng xuất", 104, MauChinh, Color.White, Color.FromArgb(140, 190, 175));
        b.FlatAppearance.MouseOverBackColor = MauChinhDam;
        return b;
    }

    private static Button TaoNut(string chu, int rong, Color nen, Color chuMau, Color vien)
    {
        // AutoSize + GrowOnly: nút không bao giờ nhỏ hơn chữ bên trong
        var b = new Button
        {
            Text = chu, MinimumSize = S(rong, 34), Size = S(rong, 34), AutoSize = true, AutoSizeMode = AutoSizeMode.GrowOnly,
            Padding = S(8, 0, 8, 0), FlatStyle = FlatStyle.Flat, BackColor = nen, ForeColor = chuMau,
            Font = ChuDam, Cursor = Cursors.Hand, Margin = S(6, 0, 0, 0), UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderColor = vien;
        b.FlatAppearance.BorderSize = 1;
        return b;
    }

    public static Label Nhan(string chu, Font? font = null, Color? mau = null) => new()
    {
        Text = chu, AutoSize = true, Font = font ?? Chu, ForeColor = mau ?? Color.FromArgb(33, 37, 41), Margin = S(0, 6, 0, 2)
    };

    public static void KieuBang(DataGridView g)
    {
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.None;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.RowHeadersVisible = false;
        g.AutoGenerateColumns = false;
        g.EnableHeadersVisualStyles = false;
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.GridColor = Color.FromArgb(232, 236, 234);
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeight = S(36);
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(232, 241, 238), ForeColor = MauChinhDam, Font = ChuDam,
            SelectionBackColor = Color.FromArgb(232, 241, 238), Padding = S(6, 0, 6, 0)
        };
        g.DefaultCellStyle = new DataGridViewCellStyle
        {
            Font = Chu, ForeColor = Color.FromArgb(33, 37, 41), BackColor = Color.White,
            SelectionBackColor = Color.FromArgb(207, 228, 221), SelectionForeColor = Color.Black, Padding = S(6, 0, 6, 0)
        };
        g.RowTemplate.Height = S(32);
    }

    public static DataGridViewTextBoxColumn Cot(string tieuDe, string thuocTinh, int rong, bool gian = false) => new()
    {
        HeaderText = tieuDe, DataPropertyName = thuocTinh, Width = S(rong), MinimumWidth = S(rong),
        AutoSizeMode = gian ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.None,
        SortMode = DataGridViewColumnSortMode.NotSortable
    };

    /// <summary>
    /// Đặt kích thước vùng làm việc của cửa sổ theo kích thước thiết kế (đã nhân tỉ lệ).
    /// Tắt AutoScale của WinForms vì mọi kích thước đã được nhân tỉ lệ sẵn, tránh phóng to hai lần.
    /// </summary>
    public static void DatCoCuaSo(Form f, int rong, int cao)
    {
        f.AutoScaleMode = AutoScaleMode.None;
        f.ClientSize = S(rong, cao);
    }

    public static string Tien(decimal? v) => v.HasValue ? v.Value.ToString("N0", new System.Globalization.CultureInfo("vi-VN")) + " đ/giờ" : "—";
}
