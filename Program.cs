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
            Application.ThreadException += (s, e) => BeklenmeyenHata(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => BeklenmeyenHata(e.ExceptionObject as Exception);

            Application.Run(new Form1());
        }

        private static void BeklenmeyenHata(Exception? ex)
        {
            // Hata türüne göre anlaşılır mesaj gösterilir, ayrıntı yerel günlüğe yazılır
            YatirimTakip.Helpers.HataMesaji.Goster(ex ?? new Exception("Bilinmeyen hata"), "Beklenmeyen bir sorun oluştu");
        }
    }
}