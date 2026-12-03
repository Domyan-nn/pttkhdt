using System.Security.Cryptography;

namespace S2Nhom10.QuanLyNhanVien.Data;

/// <summary>Băm mật khẩu bằng PBKDF2-SHA256 có salt (BR01, NFR01 – theo OWASP Password Storage).</summary>
public static class MatKhau
{
    private const int SoVong = 100_000;
    private const int DoDai = 32;

    public static (string Bam, string Salt) Bam(string matKhau)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var bam = Rfc2898DeriveBytes.Pbkdf2(matKhau, salt, SoVong, HashAlgorithmName.SHA256, DoDai);
        return (Convert.ToBase64String(bam), Convert.ToBase64String(salt));
    }

    public static bool KhopVoi(string matKhau, string bamLuu, string saltLuu)
    {
        var bam = Rfc2898DeriveBytes.Pbkdf2(matKhau, Convert.FromBase64String(saltLuu), SoVong, HashAlgorithmName.SHA256, DoDai);
        return CryptographicOperations.FixedTimeEquals(bam, Convert.FromBase64String(bamLuu));
    }
}
