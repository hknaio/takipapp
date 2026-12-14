namespace WinFormsApp1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Yakalanmayan hatalarda program ham hata penceresiyle çökmesin; kullanıcıya anlaşılır mesaj verilsin
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => BeklenmeyenHata();
            AppDomain.CurrentDomain.UnhandledException += (s, e) => BeklenmeyenHata();

            Application.Run(new Form1());
        }

        private static void BeklenmeyenHata()
        {
            try
            {
                MessageBox.Show(
                    "Beklenmeyen bir sorun oluştu. Yaptığınız işlemi yeniden deneyin. " +
                    "Veritabanı bağlantısı kopmuş olabilir; ağ bağlantınızı kontrol edin. " +
                    "Sorun devam ederse programı kapatıp yeniden açın ve sistem yöneticisine bildirin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch
            {
                // mesaj gösterilemiyorsa yapılacak bir şey yok
            }
        }
    }
}