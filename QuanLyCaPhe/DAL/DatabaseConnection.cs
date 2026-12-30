using System.Configuration;
using Microsoft.Data.SqlClient;

namespace QuanLyCaPhe.DAL
{
    // Noi duy nhat quan ly chuoi ket noi toi SQL Server
    public static class DatabaseConnection
    {
        private static string _chuoiKetNoi;

        public static string ChuoiKetNoi
        {
            get
            {
                if (_chuoiKetNoi == null)
                {
                    var cs = ConfigurationManager.ConnectionStrings["QuanLyCaPhe"];
                    if (cs == null)
                        throw new InvalidOperationException("Không tìm thấy chuỗi kết nối 'QuanLyCaPhe' trong App.config.");
                    _chuoiKetNoi = cs.ConnectionString;
                }
                return _chuoiKetNoi;
            }
            set { _chuoiKetNoi = value; }
        }

        public static SqlConnection TaoKetNoi()
        {
            return new SqlConnection(ChuoiKetNoi);
        }

        public static bool KiemTraKetNoi(out string loi)
        {
            try
            {
                using (SqlConnection conn = TaoKetNoi())
                {
                    conn.Open();
                }
                loi = null;
                return true;
            }
            catch (Exception ex)
            {
                loi = ex.Message;
                return false;
            }
        }
    }
}
