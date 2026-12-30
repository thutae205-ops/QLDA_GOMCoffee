namespace QuanLyCaPhe.Helpers
{
    // Doc logo, icon cua quan trong thu muc Resources
    public static class TaiNguyen
    {
        // logo.png: mau nau; logo_kem.png: mau kem cho nen toi; logo_coc_kem.png: chi chiec coc
        public const string LogoDayDuNenToi = "logo_kem.png";
        public const string LogoCocNenToi = "logo_coc_kem.png";

        private static readonly Dictionary<string, Image> _anh = new Dictionary<string, Image>();
        private static Icon _icon;

        private static string DuongDan(string tenFile)
        {
            return Path.Combine(AppContext.BaseDirectory, "Resources", tenFile);
        }

        public static Image LayLogo(string tenFile = "logo.png")
        {
            try
            {
                if (!_anh.ContainsKey(tenFile) && File.Exists(DuongDan(tenFile)))
                {
                    // doc qua MemoryStream de khong khoa file
                    byte[] data = File.ReadAllBytes(DuongDan(tenFile));
                    _anh[tenFile] = Image.FromStream(new MemoryStream(data));
                }
            }
            catch
            {
                return null;
            }
            return _anh.TryGetValue(tenFile, out Image img) ? img : null;
        }

        public static Icon LayIcon()
        {
            try
            {
                if (_icon == null && File.Exists(DuongDan("logo.ico")))
                    _icon = new Icon(DuongDan("logo.ico"));
            }
            catch
            {
                _icon = null;
            }
            return _icon ?? SystemIcons.Application;
        }
    }
}
