using QuanLyCaPhe.DAL;
using QuanLyCaPhe.GUI;
using QuanLyCaPhe.GUI.Dialogs;
using QuanLyCaPhe.Helpers;

namespace QuanLyCaPhe
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.ThreadException += (s, e) => ThongBao.Loi("Đã xảy ra lỗi: " + e.Exception.Message);
            Thread.CurrentThread.CurrentCulture = DinhDang.VietNam;

            // Kiem tra ket noi truoc khi mo man hinh dang nhap
            if (!DatabaseConnection.KiemTraKetNoi(out string loi))
            {
                ThongBao.Loi("Không kết nối được cơ sở dữ liệu.\n\n" + loi +
                    "\n\nHãy kiểm tra SQL Server đang chạy và chuỗi kết nối trong file QuanLyCaPhe.dll.config.");
                return;
            }

            // Dang xuat thi quay lai man hinh dang nhap
            while (true)
            {
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;
                }
                using (var main = new MainForm())
                {
                    Application.Run(main);
                    if (!main.DaDangXuat) break;
                }
            }
        }
    }
}
