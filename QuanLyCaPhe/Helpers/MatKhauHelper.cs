using System.Security.Cryptography;
using System.Text;

namespace QuanLyCaPhe.Helpers
{
    // Bam mat khau bang PBKDF2 (SHA256) co muoi, khong luu mat khau goc
    public static class MatKhauHelper
    {
        private const int SoVongLap = 100000;
        private const int DoDaiHash = 32;

        public static string TaoMuoi()
        {
            byte[] muoi = RandomNumberGenerator.GetBytes(16);
            return Convert.ToBase64String(muoi);
        }

        public static string BamMatKhau(string matKhau, string muoi)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(matKhau),
                Convert.FromBase64String(muoi), SoVongLap, HashAlgorithmName.SHA256, DoDaiHash);
            return Convert.ToBase64String(hash);
        }

        public static bool KiemTra(string matKhau, string muoi, string hashDaLuu)
        {
            byte[] hashMoi = Convert.FromBase64String(BamMatKhau(matKhau, muoi));
            byte[] hashCu = Convert.FromBase64String(hashDaLuu);
            return CryptographicOperations.FixedTimeEquals(hashMoi, hashCu);
        }
    }
}
