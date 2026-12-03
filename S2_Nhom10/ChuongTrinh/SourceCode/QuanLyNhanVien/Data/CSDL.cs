using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace S2Nhom10.QuanLyNhanVien.Data;

/// <summary>Kết nối cơ sở dữ liệu; chuỗi kết nối đọc từ appsettings.json.</summary>
public static class CSDL
{
    private static string? _chuoiKetNoi;

    public static string ChuoiKetNoi
    {
        get
        {
            if (_chuoiKetNoi != null) return _chuoiKetNoi;
            var tep = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(tep))
                throw new InvalidOperationException("Không tìm thấy appsettings.json cạnh chương trình.");
            using var json = JsonDocument.Parse(File.ReadAllText(tep));
            _chuoiKetNoi = json.RootElement.GetProperty("ChuoiKetNoi").GetString()
                           ?? throw new InvalidOperationException("Thiếu ChuoiKetNoi trong appsettings.json.");
            return _chuoiKetNoi;
        }
        set => _chuoiKetNoi = value;
    }

    /// <summary>Mở kết nối; nếu giaoDich = true thì các lệnh chạy trong cùng một giao dịch (NFR02).</summary>
    public static GiaoDich Mo(bool giaoDich = false)
    {
        var cn = new SqlConnection(ChuoiKetNoi);
        cn.Open();
        return new GiaoDich(cn, giaoDich ? cn.BeginTransaction() : null);
    }
}

/// <summary>Gói một kết nối (và giao dịch nếu có). Hủy mà chưa XacNhan() thì giao dịch được hoàn tác.</summary>
public sealed class GiaoDich : IDisposable
{
    public SqlConnection KetNoi { get; }
    public SqlTransaction? Tx { get; }
    private bool _daXacNhan;

    internal GiaoDich(SqlConnection cn, SqlTransaction? tx) { KetNoi = cn; Tx = tx; }

    public SqlCommand Lenh(string sql, params (string Ten, object? GiaTri)[] thamSo)
    {
        var cmd = new SqlCommand(sql, KetNoi, Tx);
        foreach (var (ten, giaTri) in thamSo)
            cmd.Parameters.AddWithValue(ten, giaTri ?? DBNull.Value);
        return cmd;
    }

    public int ThucThi(string sql, params (string, object?)[] thamSo)
    {
        using var cmd = Lenh(sql, thamSo);
        return cmd.ExecuteNonQuery();
    }

    public T? GiaTri<T>(string sql, params (string, object?)[] thamSo)
    {
        using var cmd = Lenh(sql, thamSo);
        var kq = cmd.ExecuteScalar();
        return kq == null || kq is DBNull ? default : (T)Convert.ChangeType(kq, Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T));
    }

    public void XacNhan() { Tx?.Commit(); _daXacNhan = true; }

    public void Dispose()
    {
        if (Tx != null && !_daXacNhan)
        {
            try { Tx.Rollback(); } catch { /* kết nối đã đóng */ }
        }
        Tx?.Dispose();
        KetNoi.Dispose();
    }
}
