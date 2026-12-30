using Microsoft.Data.SqlClient;

namespace QuanLyCaPhe.DAL
{
    // Lop cha generic cho cac DAL, lop con chi can viet ham doc 1 dong
    public abstract class BaseDAL<T>
    {
        protected abstract T DocDong(SqlDataReader r);

        protected List<T> LayDanhSach(string sql, params SqlParameter[] thamSo)
        {
            return DbHelper.DocDanhSach(sql, DocDong, thamSo);
        }

        protected T LayMot(string sql, params SqlParameter[] thamSo)
        {
            return DbHelper.DocDanhSach(sql, DocDong, thamSo).FirstOrDefault();
        }

        protected static SqlParameter P(string ten, object giaTri)
        {
            return DbHelper.P(ten, giaTri);
        }
    }
}
