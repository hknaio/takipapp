using System.ComponentModel;
using WinFormsApp1.Data;

namespace YatirimTakip.Helpers
{
    /// <summary>
    /// Proje ekranlarındaki (UCProje, UCProjeSu, UCProjeSanat, UCProjeTarimsal) yıl filtresi.
    /// Yıllar yatırım programlarındaki yıldan gelir; açılışta güncel yıl seçilir.
    /// </summary>
    internal static class ProjeYilFiltresi
    {
        public static void Doldur(ComboBox cmbYil, AppDbContext db)
        {
            // Ekran yeniden yüklenirse (kayıt ekleme/silme sonrası) kullanıcının seçtiği yıl korunur
            int secili = cmbYil.SelectedItem is int s ? s : DateTime.Now.Year;

            var yillar = db.YatirimProgramis.Select(y => y.Yil).Distinct().ToList();
            if (!yillar.Contains(DateTime.Now.Year))
                yillar.Add(DateTime.Now.Year);

            cmbYil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYil.DataSource = yillar.OrderByDescending(y => y).ToList();
            cmbYil.SelectedItem = yillar.Contains(secili) ? secili : DateTime.Now.Year;
        }

        /// <summary>
        /// Raporlar ve diğer ekranlar için: kendi kısa ömürlü bağlantısıyla yıllar doldurulur.
        /// Tasarım zamanında çalışmaz; veritabanına ulaşılamazsa sabit bir yıl aralığı gösterilir.
        /// </summary>
        public static void Doldur(ComboBox cmbYil)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            try
            {
                using var db = new AppDbContext();
                Doldur(cmbYil, db);
            }
            catch
            {
                cmbYil.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbYil.DataSource = Enumerable.Range(DateTime.Now.Year - 2, 8).Reverse().ToList();
                cmbYil.SelectedItem = DateTime.Now.Year;
            }
        }

        public static int Yil(ComboBox cmbYil) => cmbYil.SelectedItem is int y ? y : DateTime.Now.Year;
    }
}
