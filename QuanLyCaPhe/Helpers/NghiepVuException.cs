namespace QuanLyCaPhe.Helpers
{
    // Loi do nguoi dung nhap sai hoac vi pham quy tac nghiep vu
    public class NghiepVuException : Exception
    {
        public NghiepVuException(string message) : base(message) { }
    }
}
