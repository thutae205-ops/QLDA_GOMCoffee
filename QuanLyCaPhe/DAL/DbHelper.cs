using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.DAL
{
    // Cac ham dung chung de chay cau lenh SQL co tham so
    public static class DbHelper
    {
        public static SqlParameter P(string ten, object giaTri)
        {
            return new SqlParameter(ten, giaTri ?? DBNull.Value);
        }

        public static List<T> DocDanhSach<T>(string sql, Func<SqlDataReader, T> docDong, params SqlParameter[] thamSo)
        {
            var ketQua = new List<T>();
            try
            {
                using (SqlConnection conn = DatabaseConnection.TaoKetNoi())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(thamSo);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            ketQua.Add(docDong(reader));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw ChuyenLoi(ex);
            }
            return ketQua;
        }

        public static int ThucThi(string sql, params SqlParameter[] thamSo)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.TaoKetNoi())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(thamSo);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                throw ChuyenLoi(ex);
            }
        }

        public static object LayGiaTri(string sql, params SqlParameter[] thamSo)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.TaoKetNoi())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddRange(thamSo);
                    conn.Open();
                    object kq = cmd.ExecuteScalar();
                    return kq == DBNull.Value ? null : kq;
                }
            }
            catch (SqlException ex)
            {
                throw ChuyenLoi(ex);
            }
        }

        // Dung SqlDataAdapter do du lieu vao DataTable (cho bang thong ke)
        public static DataTable LayBang(string sql, params SqlParameter[] thamSo)
        {
            try
            {
                using (SqlConnection conn = DatabaseConnection.TaoKetNoi())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.AddRange(thamSo);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (SqlException ex)
            {
                throw ChuyenLoi(ex);
            }
        }

        // Chay nhieu lenh trong 1 transaction, loi o dau thi rollback het
        public static T ChayTransaction<T>(Func<SqlConnection, SqlTransaction, T> congViec)
        {
            using (SqlConnection conn = DatabaseConnection.TaoKetNoi())
            {
                try
                {
                    conn.Open();
                }
                catch (SqlException ex)
                {
                    throw ChuyenLoi(ex);
                }
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        T ketQua = congViec(conn, tran);
                        tran.Commit();
                        return ketQua;
                    }
                    catch (SqlException ex)
                    {
                        tran.Rollback();
                        throw ChuyenLoi(ex);
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public static SqlCommand TaoLenh(string sql, SqlConnection conn, SqlTransaction tran, params SqlParameter[] thamSo)
        {
            SqlCommand cmd = new SqlCommand(sql, conn, tran);
            cmd.Parameters.AddRange(thamSo);
            return cmd;
        }

        // Doi loi SQL thanh thong bao de hieu cho nguoi dung
        public static Exception ChuyenLoi(SqlException ex)
        {
            switch (ex.Number)
            {
                case 2627:
                case 2601:
                    return new NghiepVuException("Dữ liệu bị trùng (tên hoặc số điện thoại đã tồn tại).");
                case 547:
                    return new NghiepVuException("Không thể thực hiện vì dữ liệu đang được sử dụng ở nơi khác hoặc vi phạm ràng buộc.");
                case 4060:
                case 18456:
                    return new Exception("Không đăng nhập được vào database QuanLyCaPhe. Hãy kiểm tra đã chạy script tạo database chưa.", ex);
                case -2:
                    return new Exception("Hết thời gian chờ khi truy vấn database.", ex);
                case 53:
                case -1:
                case 2:
                case 26:
                    return new Exception("Không kết nối được SQL Server. Kiểm tra dịch vụ SQL Server và chuỗi kết nối trong App.config.", ex);
                default:
                    return new Exception("Lỗi cơ sở dữ liệu: " + ex.Message, ex);
            }
        }

        // Cac ham doc cot cho gon, xu ly gia tri NULL
        public static string DocChuoi(SqlDataReader r, string cot)
        {
            object v = r[cot];
            return v == DBNull.Value ? null : v.ToString();
        }

        public static int? DocSoNguyen(SqlDataReader r, string cot)
        {
            object v = r[cot];
            return v == DBNull.Value ? (int?)null : Convert.ToInt32(v);
        }

        public static decimal? DocSoThuc(SqlDataReader r, string cot)
        {
            object v = r[cot];
            return v == DBNull.Value ? (decimal?)null : Convert.ToDecimal(v);
        }

        public static DateTime? DocNgay(SqlDataReader r, string cot)
        {
            object v = r[cot];
            return v == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(v);
        }
    }
}
