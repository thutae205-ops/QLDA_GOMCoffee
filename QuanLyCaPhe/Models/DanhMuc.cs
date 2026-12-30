using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe.Models
{
    public class DanhMuc
    {
        private string _tenDanhMuc;

        public DanhMuc() { }

        public DanhMuc(int maDM, string tenDanhMuc)
        {
            MaDM = maDM;
            TenDanhMuc = tenDanhMuc;
        }

        public int MaDM { get; set; }
        public string MoTa { get; set; }
        public int SoSanPham { get; set; }

        public string TenDanhMuc
        {
            get => _tenDanhMuc;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new NghiepVuException("Tên danh mục không được để trống.");
                _tenDanhMuc = value.Trim();
            }
        }

        public override string ToString()
        {
            return TenDanhMuc;
        }
    }
}
