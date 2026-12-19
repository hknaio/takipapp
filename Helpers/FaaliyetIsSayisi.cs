using System.Globalization;

namespace YatirimTakip.Helpers
{
    /// <summary>
    /// Faaliyet raporlarının (Su, Tarımsal, Destek) en altına "Yapılan İş Sayısı" satırını ekler.
    /// Her imalat sütunu için, o imalattan iş yapılan köy sayısı yazılır; aynı ilçedeki aynı köy,
    /// kaç kayıt olursa olsun bir kez sayılır.
    /// </summary>
    internal static class FaaliyetIsSayisi
    {
        /// <param name="Imalat">İmalat adı (sütun adıyla aynı)</param>
        /// <param name="Yedek">Köy adı boşsa kaydın kendisini ayırt eden anahtar</param>
        internal record Kayit(string Imalat, string Ilce, string Koy, string Yedek);

        /// <summary>İlk sütun etiket; imalat sütunları ilkImalatSutunu sütunundan başlar (varsayılan 1).</summary>
        internal static void SatirEkle(DataGridView grid, IEnumerable<Kayit> kayitlar, IList<string> imalatlar, int ilkImalatSutunu = 1)
        {
            var tr = new CultureInfo("tr-TR");
            var liste = kayitlar.Where(k => k.Imalat != null).ToList();

            int index = grid.Rows.Add();
            var satir = grid.Rows[index];
            satir.Cells[0].Value = "Yapılan İş Sayısı";

            for (int i = 0; i < imalatlar.Count; i++)
            {
                int adet = liste.Where(k => k.Imalat == imalatlar[i])
                    .Select(k => string.IsNullOrWhiteSpace(k.Koy)
                        ? k.Yedek
                        : (k.Ilce ?? string.Empty).Trim().ToLower(tr) + "|" + k.Koy.Trim().ToLower(tr))
                    .Distinct()
                    .Count();

                satir.Cells[i + ilkImalatSutunu].Value = adet;
                satir.Cells[i + ilkImalatSutunu].Style.Format = "N0";
            }

            satir.DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 225);
            satir.DefaultCellStyle.Font = new Font(grid.Font, FontStyle.Bold);
        }
    }
}
